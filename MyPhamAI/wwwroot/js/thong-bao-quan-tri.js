(() => {
    'use strict';

    if (!window.signalR) return;

    const button = document.querySelector('[data-admin-notification-button]');
    const menu = document.querySelector('[data-admin-notification-menu]');
    if (!button || !menu) return;

    const isAdmin = document.body.dataset.adminRole === 'admin';
    let currentTotal = Number(menu.querySelector('[data-admin-notification-total]')?.textContent || 0);
    let reconnectTimer;

    const definitions = [
        { key: 'chatDangCho', icon: '◉', title: 'Khách đang chờ tư vấn', note: 'Tiếp nhận cuộc trò chuyện mới', adminUrl: '/Admin/LiveChats', staffUrl: '/Staff/LiveChat' },
        { key: 'donChoXacNhan', icon: '□', title: 'Đơn hàng chưa xác nhận', note: 'Kiểm tra và xác nhận đơn mới', adminUrl: '/Admin/DonHangs?trangThai=ChoXacNhan', staffUrl: '/Admin/DonHangs?trangThai=ChoXacNhan' },
        { key: 'thanhToanDangCho', icon: '₫', title: 'Thanh toán đang chờ', note: 'Đối soát giao dịch khách hàng', adminUrl: '/Admin/ThanhToans?trangThai=ChoThanhToan', adminOnly: true },
        { key: 'phieuNhapDangCho', icon: '↓', title: 'Phiếu nhập chờ xác nhận', note: 'Xử lý nghiệp vụ nhập kho', adminUrl: '/Admin/PhieuNhaps', staffUrl: '/Admin/PhieuNhaps' },
        { key: 'phieuXuatDangCho', icon: '↑', title: 'Phiếu xuất chờ xác nhận', note: 'Xử lý nghiệp vụ xuất kho', adminUrl: '/Admin/PhieuXuats', staffUrl: '/Admin/PhieuXuats' },
        { key: 'kiemKeDangCho', icon: '✓', title: 'Kiểm kê chờ xác nhận', note: 'Kiểm tra chênh lệch tồn kho', adminUrl: '/Admin/PhieuKiemKes', staffUrl: '/Admin/PhieuKiemKes' }
    ];

    const displayCount = count => count > 99 ? '99+' : String(count);

    function updateSidebar(snapshot) {
        document.querySelectorAll('[data-admin-notification-key]').forEach(link => {
            const count = Number(snapshot[link.dataset.adminNotificationKey] || 0);
            let badge = link.querySelector('.quan-tri-thong-bao');
            if (count <= 0) {
                badge?.remove();
                return;
            }
            if (!badge) {
                badge = document.createElement('b');
                badge.className = 'quan-tri-thong-bao';
                link.append(badge);
            }
            badge.textContent = displayCount(count);
            badge.title = `${count} công việc đang chờ`;
        });
    }

    function createHeader(total) {
        const header = document.createElement('header');
        const text = document.createElement('div');
        const small = document.createElement('small');
        const strong = document.createElement('strong');
        const totalBadge = document.createElement('b');
        small.textContent = 'Trung tâm thông báo';
        strong.textContent = 'Việc cần xử lý';
        totalBadge.dataset.adminNotificationTotal = '';
        totalBadge.textContent = String(total);
        text.append(small, strong);
        header.append(text, totalBadge);
        return header;
    }

    function updateMenu(snapshot) {
        const total = Number(snapshot.tong || 0);
        menu.replaceChildren(createHeader(total));

        if (total === 0) {
            const empty = document.createElement('div');
            empty.className = 'quan-tri-khong-thong-bao';
            const icon = document.createElement('span');
            const text = document.createElement('p');
            icon.textContent = '✓';
            text.textContent = 'Không có công việc nào đang chờ.';
            empty.append(icon, text);
            menu.append(empty);
            return;
        }

        definitions.forEach(item => {
            if (item.adminOnly && !isAdmin) return;
            const count = Number(snapshot[item.key] || 0);
            if (count <= 0) return;

            const link = document.createElement('a');
            const icon = document.createElement('span');
            const text = document.createElement('div');
            const title = document.createElement('strong');
            const note = document.createElement('small');
            const badge = document.createElement('b');
            link.href = isAdmin ? item.adminUrl : item.staffUrl;
            icon.textContent = item.icon;
            title.textContent = item.title;
            note.textContent = item.note;
            badge.textContent = String(count);
            text.append(title, note);
            link.append(icon, text, badge);
            menu.append(link);
        });
    }

    function updateButton(total) {
        let badge = button.querySelector('b');
        if (total <= 0) {
            badge?.remove();
            return;
        }
        if (!badge) {
            badge = document.createElement('b');
            button.append(badge);
        }
        badge.textContent = displayCount(total);
    }

    function showToast(message) {
        let toast = document.querySelector('.quan-tri-toast-thong-bao');
        if (!toast) {
            toast = document.createElement('div');
            toast.className = 'quan-tri-toast-thong-bao';
            toast.setAttribute('role', 'status');
            toast.setAttribute('aria-live', 'polite');
            document.body.append(toast);
        }
        toast.textContent = message;
        toast.classList.add('hien-thi');
        window.setTimeout(() => toast.classList.remove('hien-thi'), 3500);
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/hubs/live-chat')
        .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
        .build();

    async function refresh(showNewNotification) {
        if (connection.state !== signalR.HubConnectionState.Connected) return;
        try {
            const snapshot = await connection.invoke('LayThongBaoQuanTri');
            const nextTotal = Number(snapshot.tong || 0);
            updateSidebar(snapshot);
            updateMenu(snapshot);
            updateButton(nextTotal);
            if (showNewNotification && nextTotal > currentTotal) {
                showToast(`Có ${nextTotal - currentTotal} công việc mới cần xử lý.`);
            }
            currentTotal = nextTotal;
        } catch (error) {
            console.warn('Không thể cập nhật thông báo quản trị.', error);
        }
    }

    connection.on('ThongBaoQuanTriThayDoi', () => {
        refresh(true);
        window.setTimeout(() => refresh(false), 750);
    });
    connection.onreconnected(() => refresh(false));
    connection.onclose(() => {
        window.clearTimeout(reconnectTimer);
        reconnectTimer = window.setTimeout(start, 5000);
    });

    async function start() {
        if (connection.state !== signalR.HubConnectionState.Disconnected) return;
        try {
            await connection.start();
            await refresh(false);
        } catch {
            reconnectTimer = window.setTimeout(start, 5000);
        }
    }

    start();
})();
