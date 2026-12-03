(() => {
    const root = document.querySelector('[data-customer-live-chat]');
    if (!root) return;
    if (root.dataset.liveChatEnabled !== 'true') {
        root.querySelectorAll('[data-live-chat-toggle]').forEach(button => button.addEventListener('click', () => {
            window.location.assign(root.dataset.liveChatTargetUrl || '/Staff/LiveChat');
        }));
        return;
    }
    if (!window.signalR) return;
    const panel = root.querySelector('[data-live-chat-panel]');
    const status = root.querySelector('[data-live-chat-status]');
    const messages = root.querySelector('[data-live-chat-messages]');
    const form = root.querySelector('[data-live-chat-form]');
    const input = form.querySelector('input[maxlength]');
    let current = null;

    const updateMobileViewport = () => {
        const viewport = window.visualViewport;
        root.style.setProperty('--live-chat-viewport-height', `${viewport?.height ?? window.innerHeight}px`);
        root.style.setProperty('--live-chat-viewport-top', `${viewport?.offsetTop ?? 0}px`);
    };

    const setOpen = open => {
        updateMobileViewport();
        panel.hidden = !open;
        panel.setAttribute('aria-hidden', String(!open));
        root.classList.toggle('is-open', open);
        document.body.classList.toggle('live-chat-is-open', open);
        root.querySelector('.customer-live-chat__launcher')?.setAttribute('aria-expanded', String(open));
        if (open) { window.setTimeout(() => input.focus(), 120); scrollBottom(); }
    };

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/hubs/live-chat').withAutomaticReconnect().build();

    const setStatus = text => { status.textContent = text; };
    const showError = error => setStatus(error?.message || 'Có lỗi kết nối, vui lòng thử lại.');
    const scrollBottom = () => { messages.scrollTop = messages.scrollHeight; };
    const validateImage = file => {
        const extension = file.name.split('.').pop()?.toLowerCase();
        const allowed = ['image/jpeg', 'image/png', 'image/webp', 'image/gif', 'image/heic', 'image/heif', 'image/tiff', 'image/dng', 'image/x-adobe-dng'];
        if (!allowed.includes(file.type) && !['jpg', 'jpeg', 'png', 'webp', 'gif', 'heic', 'heif', 'tif', 'tiff', 'dng'].includes(extension))
            throw new Error('Chỉ hỗ trợ ảnh JPG, PNG, WEBP, GIF, HEIC, HEIF, TIFF hoặc DNG.');
        if (file.size < 1 || file.size > 100 * 1024 * 1024) throw new Error('Ảnh phải có dung lượng tối đa 100 MB.');
    };
    const createThumbnail = async file => {
        let bitmap;
        try { bitmap = await createImageBitmap(file); } catch { bitmap = null; }
        const canvas = document.createElement('canvas');
        if (bitmap) { const scale = Math.min(1, 720 / Math.max(bitmap.width, bitmap.height)); canvas.width = Math.max(1, Math.round(bitmap.width * scale)); canvas.height = Math.max(1, Math.round(bitmap.height * scale)); }
        else { canvas.width = 720; canvas.height = 480; }
        const context = canvas.getContext('2d');
        context.fillStyle = '#f5f1e7'; context.fillRect(0, 0, canvas.width, canvas.height);
        if (bitmap) { context.drawImage(bitmap, 0, 0, canvas.width, canvas.height); bitmap.close?.(); }
        else { context.fillStyle = '#1d1d1b'; context.textAlign = 'center'; context.font = '600 28px Manrope, sans-serif'; context.fillText('ẢNH CHẤT LƯỢNG CAO', canvas.width / 2, canvas.height / 2 - 8); context.font = '18px Manrope, sans-serif'; context.fillText(file.name, canvas.width / 2, canvas.height / 2 + 28, canvas.width - 60); }
        const blob = await new Promise(resolve => canvas.toBlob(resolve, 'image/jpeg', .78));
        if (!blob) throw new Error('Không thể tạo ảnh xem trước.');
        return new File([blob], 'thumbnail.jpg', { type: 'image/jpeg' });
    };
    const uploadImage = (data, token, onProgress) => new Promise((resolve, reject) => {
        const request = new XMLHttpRequest(); request.open('POST', root.dataset.liveChatUploadUrl); request.responseType = 'json';
        if (token) request.setRequestHeader('RequestVerificationToken', token);
        request.upload.addEventListener('progress', event => { if (event.lengthComputable) onProgress(Math.round(event.loaded * 100 / event.total)); });
        request.addEventListener('load', () => request.status >= 200 && request.status < 300
            ? resolve(request.response) : reject(new Error(request.response?.loi || 'Không thể tải ảnh lên.')));
        request.addEventListener('error', () => reject(new Error('Mất kết nối khi đang tải ảnh.')));
        request.send(data);
    });
    const openFullImage = url => {
        const overlay = document.createElement('div'); overlay.className = 'live-chat-lightbox';
        const close = document.createElement('button'); close.type = 'button'; close.textContent = '×'; close.setAttribute('aria-label', 'Đóng ảnh');
        const image = document.createElement('img'); image.src = url; image.alt = 'Ảnh đầy đủ';
        overlay.append(close, image); document.body.append(overlay);
        const dismiss = () => overlay.remove(); close.addEventListener('click', dismiss);
        overlay.addEventListener('click', event => { if (event.target === overlay) dismiss(); });
    };
    const appendMessage = tin => {
        if (messages.querySelector(`[data-message-id="${tin.id}"]`)) return;
        const item = document.createElement('div');
        item.dataset.messageId = tin.id;
        item.className = `live-message ${tin.vaiTroNguoiGui === 'KhachHang' ? 'live-message--mine' : ''}`;
        const name = document.createElement('small'); name.textContent = tin.tenNguoiGui;
        const time = document.createElement('time'); time.textContent = new Date(tin.ngayTao).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
        item.append(name);
        if (tin.anh) {
            const link = document.createElement('a'); link.className = 'live-chat-image-link'; link.href = tin.anh.duongDanGoc; link.dataset.fullImage = tin.anh.duongDanGoc;
            const image = document.createElement('img'); image.src = tin.anh.duongDanThumbnail; image.alt = `Ảnh do ${tin.tenNguoiGui} gửi`; image.loading = 'lazy';
            link.append(image); item.append(link);
        } else {
            const body = document.createElement('p'); body.textContent = tin.noiDung; item.append(body);
        }
        item.append(time); messages.append(item); scrollBottom();
    };
    const renderConversation = cuoc => {
        current = cuoc;
        messages.querySelectorAll('.live-message').forEach(x => x.remove());
        cuoc.tinNhans.forEach(appendMessage);
        setStatus(cuoc.trangThai === 'Waiting' ? 'Đang chờ tư vấn viên nhận yêu cầu…' : `Đang trò chuyện với ${cuoc.tenNhanVien || 'tư vấn viên'}`);
        input.disabled = false;
    };

    root.querySelectorAll('[data-live-chat-toggle]').forEach(button => button.addEventListener('click', () => {
        setOpen(panel.hidden);
    }));
    document.addEventListener('keydown', event => { if (event.key === 'Escape' && !panel.hidden) setOpen(false); });
    window.visualViewport?.addEventListener('resize', updateMobileViewport);
    window.visualViewport?.addEventListener('scroll', updateMobileViewport);

    form.addEventListener('submit', async event => {
        event.preventDefault();
        const text = input.value.trim();
        if (!text) return;
        input.disabled = true;
        try {
            if (!current) renderConversation(await connection.invoke('TaoYeuCau', text));
            else await connection.invoke('GuiTinNhan', current.id, text);
            input.value = '';
        } catch (error) { showError(error); }
        finally { if (!current || current.trangThai !== 'Closed') input.disabled = false; input.focus(); }
    });

    root.addEventListener('click', event => {
        const link = event.target.closest('[data-full-image]');
        if (!link) return; event.preventDefault(); openFullImage(link.dataset.fullImage);
    });
    root.querySelector('[data-live-chat-image]')?.addEventListener('change', async event => {
        const picker = event.currentTarget;
        const file = picker.files?.[0]; picker.value = '';
        if (!file) return;
        if (current?.trangThai === 'Closed') { showError(new Error('Cuộc tư vấn đã kết thúc.')); return; }
        try {
            validateImage(file); setStatus(`Đang chuẩn bị ảnh gốc ${(file.size / 1024 / 1024).toFixed(1)} MB…`);
            const thumbnail = await createThumbnail(file);
            const data = new FormData();
            if (current?.id) data.append('cuocTroChuyenId', current.id);
            data.append('anhGoc', file, file.name); data.append('anhThuNho', thumbnail, thumbnail.name);
            const token = form.querySelector('[name="__RequestVerificationToken"]')?.value;
            const result = await uploadImage(data, token, percent => setStatus(`Đang tải ảnh gốc · ${percent}%`));
            current = result.cuocTroChuyen;
            await connection.invoke('ThamGia', current.id);
            appendMessage(result.tinNhan);
            setStatus(current.trangThai === 'Waiting' ? 'Đang chờ tư vấn viên nhận yêu cầu…' : `Đang trò chuyện với ${current.tenNhanVien || 'tư vấn viên'}`);
        } catch (error) { showError(error); }
    });

    connection.on('NhanTinNhan', tin => { if (current?.id === tin.cuocTroChuyenId) appendMessage(tin); });
    connection.on('DaCoNhanVienNhan', cuoc => { if (current?.id === cuoc.id) { current = cuoc; setStatus(`Đang trò chuyện với ${cuoc.tenNhanVien || 'tư vấn viên'}`); } });
    connection.on('CuocTroChuyenDaDong', id => {
        if (current?.id !== id) return;
        current.trangThai = 'Closed'; input.disabled = true;
        setStatus('Cuộc tư vấn đã kết thúc');
        const note = document.createElement('p'); note.className = 'live-chat-intro'; note.textContent = 'Tư vấn viên đã kết thúc cuộc trò chuyện. Tải lại trang để tạo yêu cầu mới.'; messages.append(note); scrollBottom();
    });
    connection.on('CuocTroChuyenDaXoa', id => {
        if (current?.id !== id) return;
        current = null; messages.replaceChildren(); input.disabled = false;
        const note = document.createElement('p'); note.className = 'live-chat-intro'; note.textContent = 'Cuộc trò chuyện đã được quản trị viên xóa. Bạn có thể gửi yêu cầu mới.';
        messages.append(note); setStatus('Sẵn sàng nhận yêu cầu mới');
    });
    connection.onreconnecting(() => setStatus('Đang kết nối lại…'));
    connection.onreconnected(async () => { try { const cuoc = await connection.invoke('LayCuocTroChuyenHienTai'); if (cuoc) renderConversation(cuoc); } catch (e) { showError(e); } });

    connection.start().then(async () => {
        const cuoc = await connection.invoke('LayCuocTroChuyenHienTai');
        if (cuoc) renderConversation(cuoc);
    }).catch(showError);
})();
