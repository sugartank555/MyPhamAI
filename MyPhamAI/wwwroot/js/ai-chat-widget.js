(() => {
    "use strict";

    const widget = document.querySelector("[data-ai-chat-widget]");
    if (!widget) return;

    const panel = widget.querySelector(".ai-chat-panel");
    const toggle = widget.querySelector("[data-ai-chat-toggle]");
    const close = widget.querySelector("[data-ai-chat-close]");
    const unread = widget.querySelector("[data-ai-chat-unread]");
    const authenticated = widget.dataset.authenticated === "true";
    const messages = widget.querySelector("[data-ai-chat-messages]");
    const form = widget.querySelector("[data-ai-chat-form]");
    const input = form?.querySelector("[name='CauHoi']");
    const send = widget.querySelector("[data-ai-chat-send]");
    const error = widget.querySelector("[data-ai-chat-error]");
    const status = widget.querySelector("[data-ai-chat-status]");
    const statusRow = status?.closest(".ai-chat-panel__status");
    let historyLoaded = false;
    let sending = false;

    const cleanAssistantText = value => String(value ?? "")
        .replace(/\*\*(.*?)\*\*/gs, "$1")
        .replace(/^#{1,6}\s+/gm, "")
        .replace(/^\s*[-*]\s+/gm, "• ")
        .trim();

    const updateMobileViewport = () => {
        const viewport = window.visualViewport;
        widget.style.setProperty("--ai-chat-viewport-height",
            `${viewport?.height ?? window.innerHeight}px`);
        widget.style.setProperty("--ai-chat-viewport-top",
            `${viewport?.offsetTop ?? 0}px`);
    };

    const scrollLatest = () => {
        if (messages) messages.scrollTop = messages.scrollHeight;
    };

    const addMessage = (role, content, state = "") => {
        const item = document.createElement("div");
        item.className = `ai-widget-message ai-widget-message--${role}`
            + (state ? ` ai-widget-message--${state}` : "");
        const label = document.createElement("span");
        label.textContent = role === "user" ? "Bạn" : "MyPhamAI";
        const body = document.createElement("p");
        body.textContent = content;
        item.append(label, body);
        messages.appendChild(item);
        scrollLatest();
        return item;
    };

    const setOpen = async (open) => {
        widget.classList.toggle("is-open", open);
        document.body.classList.toggle("ai-chat-is-open", open);
        panel.setAttribute("aria-hidden", String(!open));
        toggle.setAttribute("aria-expanded", String(open));
        toggle.setAttribute("aria-label", open ? "Đóng tư vấn AI" : "Mở tư vấn AI");
        if (!open) return;

        updateMobileViewport();
        unread.hidden = true;
        if (authenticated && !historyLoaded) await loadHistory();
        window.setTimeout(() => input?.focus(), 180);
    };

    const loadHistory = async () => {
        historyLoaded = true;
        try {
            const response = await fetch(widget.dataset.historyUrl, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            if (!response.ok || !response.headers.get("content-type")?.includes("application/json")) {
                throw new Error("Không tải được lịch sử tư vấn.");
            }
            const result = await response.json();
            messages.replaceChildren();
            if (!result.tinNhans?.length) {
                addMessage("ai", "Xin chào. Hôm nay làn da của bạn đang cảm thấy thế nào?");
            } else {
                result.tinNhans.forEach(message => {
                    const isUser = message.vaiTro === "KhachHang";
                    const item = addMessage(isUser ? "user" : "ai",
                        isUser ? message.noiDung : cleanAssistantText(message.noiDung));
                    if (!isUser) window.MyPhamChatProducts.render(item, message.goiYSanPhams);
                });
                scrollLatest();
            }
            status.textContent = result.deepSeekDaCauHinh
                ? "DeepSeek AI đang trực tuyến"
                : "Đang dùng chế độ tư vấn cơ bản";
            statusRow.classList.toggle("is-online", result.deepSeekDaCauHinh);
        } catch (requestError) {
            messages.replaceChildren();
            addMessage("ai", requestError.message, "error");
            status.textContent = "Chưa kết nối được";
        }
    };

    toggle.addEventListener("click", () => setOpen(!widget.classList.contains("is-open")));
    close.addEventListener("click", () => setOpen(false));
    document.addEventListener("keydown", event => {
        if (event.key === "Escape" && widget.classList.contains("is-open")) setOpen(false);
    });

    form?.addEventListener("submit", async event => {
        event.preventDefault();
        if (sending) {
            error.textContent = "AI đang trả lời câu trước. Bạn có thể tiếp tục soạn câu tiếp theo.";
            input.focus();
            return;
        }
        const question = input.value.trim();
        if (!question) {
            error.textContent = "Hãy nhập câu hỏi trước khi gửi.";
            input.focus();
            return;
        }

        const requestData = new FormData(form);
        requestData.set("CauHoi", question);
        error.textContent = "";
        addMessage("user", question);
        input.value = "";
        input.style.height = "auto";
        input.focus();
        const pending = addMessage("ai", "Đang phân tích làn da của bạn…", "pending");
        sending = true;
        send.disabled = true;

        try {
            const response = await fetch(widget.dataset.sendUrl, {
                method: "POST",
                body: requestData,
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            if (response.redirected && response.url.includes("/tai-khoan/dang-nhap")) {
                throw new Error("Phiên đăng nhập đã hết hạn. Hãy tải lại trang để đăng nhập.");
            }
            const contentType = response.headers.get("content-type") ?? "";
            const result = contentType.includes("application/json") ? await response.json() : {};
            if (!response.ok || !result.traLoi) {
                throw new Error(result.loi || (response.status === 429
                    ? "Bạn đang gửi quá nhanh. Hãy chờ một chút rồi thử lại."
                    : "Trợ lý chưa phản hồi. Hãy thử lại sau ít phút."));
            }

            pending.classList.remove("ai-widget-message--pending");
            pending.querySelector("p").textContent = cleanAssistantText(result.traLoi);
            window.MyPhamChatProducts.render(pending, result.goiYSanPhams);
            if (result.daDungTraLoiDuPhong) {
                const note = document.createElement("small");
                note.textContent = "DeepSeek chưa phản hồi; đây là tư vấn cơ bản của hệ thống.";
                pending.appendChild(note);
            }
            if (!widget.classList.contains("is-open")) unread.hidden = false;
        } catch (requestError) {
            pending.classList.remove("ai-widget-message--pending");
            pending.classList.add("ai-widget-message--error");
            pending.querySelector("p").textContent = requestError.message;
        } finally {
            sending = false;
            send.disabled = false;
            scrollLatest();
            input.focus();
        }
    });

    input?.addEventListener("input", () => {
        input.style.height = "auto";
        input.style.height = `${Math.min(input.scrollHeight, 90)}px`;
    });
    input?.addEventListener("keydown", event => {
        if (event.key === "Enter" && !event.shiftKey) {
            event.preventDefault();
            form.requestSubmit();
        }
    });

    window.visualViewport?.addEventListener("resize", () => {
        updateMobileViewport();
        window.setTimeout(scrollLatest, 60);
    });
    window.visualViewport?.addEventListener("scroll", updateMobileViewport);
})();
