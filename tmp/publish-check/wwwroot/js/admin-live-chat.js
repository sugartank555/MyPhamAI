(() => {
    document.querySelectorAll('[data-confirm-delete]').forEach(form => form.addEventListener('submit', event => {
        if (!confirm('Xóa vĩnh viễn cuộc trò chuyện này? Toàn bộ tin nhắn, ảnh gốc và thumbnail sẽ không thể khôi phục.')) event.preventDefault();
    }));

    if (!window.signalR) return;
    const connection = new signalR.HubConnectionBuilder().withUrl('/hubs/live-chat').withAutomaticReconnect().build();
    const refreshCounts = () => {
        const mappings = { Waiting: 'dangCho', Active: 'dangTuVan', Closed: 'daGiaiQuyet' };
        Object.entries(mappings).forEach(([status, sectionId]) => {
            const count = document.querySelectorAll(`#${sectionId} .admin-chat-card[data-admin-chat-status="${status}"]`).length;
            const output = document.querySelector(`[data-admin-count="${status}"]`); if (output) output.textContent = count;
        });
    };
    connection.on('CuocTroChuyenDaXoa', id => {
        document.querySelectorAll(`[data-admin-chat-id="${id}"]`).forEach(item => item.remove());
        refreshCounts();
        const current = document.querySelector('[data-admin-current-id]');
        if (current?.dataset.adminCurrentId === String(id)) window.location.assign('/Admin/LiveChats');
    });
    connection.start().catch(() => {});
})();
