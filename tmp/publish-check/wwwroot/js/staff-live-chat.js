(() => {
    const root = document.querySelector('[data-staff-live-chat]');
    if (!root || !window.signalR) return;
    const waiting = document.getElementById('danhSachDangCho');
    const mine = document.getElementById('danhSachCuaToi');
    const main = document.getElementById('khungTuVan');
    const toast = document.getElementById('liveChatToast');
    const connection = new signalR.HubConnectionBuilder().withUrl('/hubs/live-chat').withAutomaticReconnect().build();

    document.body.classList.add('staff-live-chat-page');
    let viewportHeight = window.visualViewport?.height || window.innerHeight;
    const syncViewport = () => {
        const height = window.visualViewport?.height || window.innerHeight;
        viewportHeight = Math.max(viewportHeight, height);
        document.documentElement.style.setProperty('--staff-live-chat-height', `${height}px`);
        document.body.classList.toggle('staff-chat-keyboard-open', viewportHeight - height > 150);
    };
    syncViewport();
    window.visualViewport?.addEventListener('resize', syncViewport);
    window.visualViewport?.addEventListener('scroll', syncViewport);
    window.addEventListener('orientationchange', () => { viewportHeight = 0; setTimeout(syncViewport, 120); });

    let toastTimer;
    const notify = (text, persistent = false) => {
        clearTimeout(toastTimer); toast.textContent = text; toast.classList.add('is-visible');
        if (!persistent) toastTimer = setTimeout(() => toast.classList.remove('is-visible'), 3500);
    };
    const hideNotify = () => { clearTimeout(toastTimer); toast.classList.remove('is-visible'); };
    const validateImage = file => {
        const extension = file.name.split('.').pop()?.toLowerCase();
        if (!['image/jpeg', 'image/png', 'image/webp', 'image/gif', 'image/heic', 'image/heif', 'image/tiff', 'image/dng', 'image/x-adobe-dng'].includes(file.type)
            && !['jpg', 'jpeg', 'png', 'webp', 'gif', 'heic', 'heif', 'tif', 'tiff', 'dng'].includes(extension))
            throw new Error('Chỉ hỗ trợ ảnh JPG, PNG, WEBP, GIF, HEIC, HEIF, TIFF hoặc DNG.');
        if (file.size < 1 || file.size > 100 * 1024 * 1024) throw new Error('Ảnh phải có dung lượng tối đa 100 MB.');
    };
    const createThumbnail = async file => {
        let bitmap;
        try { bitmap = await createImageBitmap(file); } catch { bitmap = null; }
        const canvas = document.createElement('canvas');
        if (bitmap) { const scale = Math.min(1, 720 / Math.max(bitmap.width, bitmap.height)); canvas.width = Math.max(1, Math.round(bitmap.width * scale)); canvas.height = Math.max(1, Math.round(bitmap.height * scale)); }
        else { canvas.width = 720; canvas.height = 480; }
        const context = canvas.getContext('2d'); context.fillStyle = '#f5f1e7'; context.fillRect(0, 0, canvas.width, canvas.height);
        if (bitmap) { context.drawImage(bitmap, 0, 0, canvas.width, canvas.height); bitmap.close?.(); }
        else { context.fillStyle = '#1d1d1b'; context.textAlign = 'center'; context.font = '600 28px Manrope, sans-serif'; context.fillText('ẢNH CHẤT LƯỢNG CAO', canvas.width / 2, canvas.height / 2 - 8); context.font = '18px Manrope, sans-serif'; context.fillText(file.name, canvas.width / 2, canvas.height / 2 + 28, canvas.width - 60); }
        const blob = await new Promise(resolve => canvas.toBlob(resolve, 'image/jpeg', .78));
        if (!blob) throw new Error('Không thể tạo ảnh xem trước.');
        return new File([blob], 'thumbnail.jpg', { type: 'image/jpeg' });
    };
    const uploadImage = (data, token, onProgress) => new Promise((resolve, reject) => {
        const request = new XMLHttpRequest(); request.open('POST', root.dataset.uploadUrl); request.responseType = 'json';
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
        const image = document.createElement('img'); image.src = url; image.alt = 'Ảnh đầy đủ'; overlay.append(close, image); document.body.append(overlay);
        const dismiss = () => overlay.remove(); close.addEventListener('click', dismiss); overlay.addEventListener('click', event => { if (event.target === overlay) dismiss(); });
    };
    const counts = () => {
        document.getElementById('soKhachDangCho').textContent = waiting.querySelectorAll('[data-waiting-id]').length;
        document.getElementById('soCuocCuaToi').textContent = mine.querySelectorAll('[data-open-chat]').length;
        waiting.querySelector('[data-waiting-empty]').hidden = !!waiting.querySelector('[data-waiting-id]');
    };
    const appendMessage = (list, tin) => {
        if (list.querySelector(`[data-message-id="${tin.id}"]`)) return;
        const item = document.createElement('div'); item.dataset.messageId = tin.id;
        item.className = `live-message ${tin.vaiTroNguoiGui === 'NhanVien' ? 'live-message--mine' : ''}`;
        const name = document.createElement('small'); name.textContent = tin.tenNguoiGui;
        const time = document.createElement('time'); time.textContent = new Date(tin.ngayTao).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
        item.append(name);
        if (tin.anh) {
            const link = document.createElement('a'); link.className = 'live-chat-image-link'; link.href = tin.anh.duongDanGoc; link.dataset.fullImage = tin.anh.duongDanGoc;
            const image = document.createElement('img'); image.src = tin.anh.duongDanThumbnail; image.alt = `Ảnh do ${tin.tenNguoiGui} gửi`; image.loading = 'lazy'; link.append(image); item.append(link);
            const download = document.createElement('a'); download.className = 'live-chat-download'; download.href = `/live-chat/download-image/${tin.anh.id}`; download.textContent = `↓ Tải ảnh gốc · ${(tin.anh.dungLuong / 1024 / 1024).toFixed(2)} MB`; item.append(download);
        } else { const body = document.createElement('p'); body.textContent = tin.noiDung; item.append(body); }
        item.append(time); list.append(item); list.scrollTop = list.scrollHeight;
    };
    const removeWaiting = id => { waiting.querySelector(`[data-waiting-id="${id}"]`)?.remove(); counts(); };
    const addWaiting = cuoc => {
        let card = waiting.querySelector(`[data-waiting-id="${cuoc.id}"]`);
        if (!card) {
            card = document.createElement('article'); card.className = 'waiting-card'; card.dataset.waitingId = cuoc.id;
            const top = document.createElement('div'), name = document.createElement('strong'), time = document.createElement('small');
            name.textContent = cuoc.tenKhachHang; time.textContent = new Date(cuoc.ngayTao).toLocaleString('vi-VN', { hour: '2-digit', minute: '2-digit', day: '2-digit', month: '2-digit' }); top.append(name, time);
            const preview = document.createElement('p'); const button = document.createElement('button'); button.type = 'button'; button.dataset.nhanTuVan = cuoc.id; button.textContent = 'Nhận tư vấn';
            card.append(top, preview, button); waiting.prepend(card);
        }
        card.querySelector('p').textContent = cuoc.tinNhans.at(-1)?.noiDung || '';
        counts();
    };
    const openChat = id => {
        root.classList.add('staff-chat--conversation-open');
        main.querySelector('[data-chat-placeholder]').hidden = true;
        main.querySelectorAll('[data-chat-id]').forEach(x => x.hidden = x.dataset.chatId !== String(id));
        const list = main.querySelector(`[data-chat-id="${id}"] [data-message-list]`); if (list) list.scrollTop = list.scrollHeight;
    };
    const showConversationList = () => {
        root.classList.remove('staff-chat--conversation-open');
        main.querySelectorAll('[data-chat-id]').forEach(x => x.hidden = true);
        main.querySelector('[data-chat-placeholder]').hidden = false;
    };
    const addMine = cuoc => {
        if (!mine.querySelector(`[data-open-chat="${cuoc.id}"]`)) {
            const button = document.createElement('button'); button.type = 'button'; button.className = 'my-chat-item'; button.dataset.openChat = cuoc.id; button.textContent = `${cuoc.tenKhachHang} ›`; mine.append(button);
        }
        if (!main.querySelector(`[data-chat-id="${cuoc.id}"]`)) {
            const article = document.createElement('article'); article.className = 'staff-conversation'; article.dataset.chatId = cuoc.id;
            const header = document.createElement('header'), back = document.createElement('button'), title = document.createElement('div'), name = document.createElement('strong'), online = document.createElement('span'), end = document.createElement('button');
            back.type = 'button'; back.className = 'staff-chat__back'; back.dataset.chatBack = ''; back.setAttribute('aria-label', 'Quay lại danh sách'); back.textContent = '‹';
            name.textContent = cuoc.tenKhachHang; online.textContent = 'Đang trực tuyến'; title.append(name, online); end.type = 'button'; end.dataset.ketThuc = cuoc.id; end.textContent = 'Kết thúc'; header.append(back, title, end);
            const list = document.createElement('div'); list.className = 'staff-conversation__messages'; list.dataset.messageList = '';
            cuoc.tinNhans.forEach(t => appendMessage(list, t));
            const form = document.createElement('form'); form.dataset.chatForm = cuoc.id;
            const pickerLabel = document.createElement('label'); pickerLabel.className = 'live-chat-image-picker'; pickerLabel.title = 'Gửi hình ảnh'; pickerLabel.textContent = '＋';
            const picker = document.createElement('input'); picker.type = 'file'; picker.dataset.chatImage = ''; picker.accept = 'image/*,.heic,.heif,.dng'; pickerLabel.append(picker);
            const input = document.createElement('input'); input.maxLength = 2000; input.required = true; input.autocomplete = 'off'; input.placeholder = 'Nhập nội dung tư vấn…';
            const send = document.createElement('button'); send.type = 'submit'; send.textContent = 'Gửi'; form.append(pickerLabel, input, send); article.append(header, list, form); main.append(article);
        }
        counts(); openChat(cuoc.id);
    };

    root.addEventListener('click', async event => {
        const accept = event.target.closest('[data-nhan-tu-van]');
        const open = event.target.closest('[data-open-chat]');
        const end = event.target.closest('[data-ket-thuc]');
        const back = event.target.closest('[data-chat-back]');
        const imageLink = event.target.closest('[data-full-image]');
        if (imageLink) { event.preventDefault(); openFullImage(imageLink.dataset.fullImage); }
        if (back) showConversationList();
        if (open) openChat(open.dataset.openChat);
        if (accept) { accept.disabled = true; try { const cuoc = await connection.invoke('NhanTuVan', Number(accept.dataset.nhanTuVan)); removeWaiting(cuoc.id); addMine(cuoc); } catch (e) { notify(e.message); removeWaiting(accept.dataset.nhanTuVan); } finally { accept.disabled = false; } }
        if (end && confirm('Kết thúc cuộc tư vấn này?')) { try { await connection.invoke('KetThuc', Number(end.dataset.ketThuc)); } catch (e) { notify(e.message); } }
    });
    root.addEventListener('submit', async event => {
        const form = event.target.closest('[data-chat-form]'); if (!form) return; event.preventDefault();
        const input = form.querySelector('input:not([type="file"])'), text = input.value.trim(); if (!text) return;
        input.disabled = true; try { await connection.invoke('GuiTinNhan', Number(form.dataset.chatForm), text); input.value = ''; } catch (e) { notify(e.message); } finally { input.disabled = false; input.focus(); }
    });
    root.addEventListener('change', async event => {
        const picker = event.target.closest('[data-chat-image]'); if (!picker) return;
        const file = picker.files?.[0]; picker.value = ''; if (!file) return;
        const form = picker.closest('[data-chat-form]'); const id = Number(form.dataset.chatForm); picker.disabled = true;
        try {
            validateImage(file); notify(`Đang chuẩn bị ảnh gốc ${(file.size / 1024 / 1024).toFixed(1)} MB…`, true); const thumbnail = await createThumbnail(file);
            const data = new FormData(); data.append('cuocTroChuyenId', id); data.append('anhGoc', file, file.name); data.append('anhThuNho', thumbnail, thumbnail.name);
            const token = document.querySelector('[data-live-chat-token] [name="__RequestVerificationToken"]')?.value;
            const result = await uploadImage(data, token, percent => notify(`Đang tải ảnh gốc · ${percent}%`, true)); hideNotify();
            const list = main.querySelector(`[data-chat-id="${id}"] [data-message-list]`); if (list) appendMessage(list, result.tinNhan);
        } catch (e) { notify(e.message); } finally { picker.disabled = false; }
    });

    connection.on('YeuCauDangChoThayDoi', cuoc => { addWaiting(cuoc); notify(`${cuoc.tenKhachHang} đang chờ tư vấn`); });
    connection.on('YeuCauDaDuocNhan', (id, employeeId) => removeWaiting(id));
    connection.on('NhanTinNhan', tin => { const list = main.querySelector(`[data-chat-id="${tin.cuocTroChuyenId}"] [data-message-list]`); if (list) appendMessage(list, tin); });
    connection.on('TinNhanKhachHang', tin => { const card = waiting.querySelector(`[data-waiting-id="${tin.cuocTroChuyenId}"]`); if (card) card.querySelector('p').textContent = tin.noiDung; });
    connection.on('CuocTroChuyenDaDong', id => { main.querySelector(`[data-chat-id="${id}"]`)?.remove(); mine.querySelector(`[data-open-chat="${id}"]`)?.remove(); showConversationList(); counts(); });
    connection.on('CuocTroChuyenDaXoa', id => { removeWaiting(id); main.querySelector(`[data-chat-id="${id}"]`)?.remove(); mine.querySelector(`[data-open-chat="${id}"]`)?.remove(); showConversationList(); counts(); notify('Một cuộc trò chuyện đã được quản trị viên xóa.'); });
    const joinMine = () => Promise.all([...mine.querySelectorAll('[data-open-chat]')].map(x => connection.invoke('ThamGia', Number(x.dataset.openChat))));
    connection.onreconnected(joinMine);
    connection.start().then(joinMine).catch(e => notify(e.message));
    counts();
})();
