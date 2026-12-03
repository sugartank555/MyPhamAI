(() => {
    "use strict";

    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    const touchDevice = window.matchMedia("(hover: none) and (pointer: coarse)").matches;

    // Giữ cuộn native trên thiết bị cảm ứng và khi người dùng yêu cầu giảm chuyển động.
    if (reducedMotion || touchDevice || !window.Lenis || !window.gsap || !window.ScrollTrigger) return;

    gsap.registerPlugin(ScrollTrigger);

    // Thông số tạo cảm giác hơi chậm, có trọng lượng nhưng vẫn phản hồi tự nhiên.
    const lenis = new Lenis({
        duration: 1.4,
        smoothWheel: true,
        wheelMultiplier: 0.7,
        touchMultiplier: 1,
        syncTouch: false,
        anchors: true,
        easing: (t) => 1 - Math.pow(1 - t, 4),
        prevent: (node) => node instanceof Element && Boolean(node.closest(".chat-messages, .cart-drawer, .mobile-menu, .search-panel, .table-responsive"))
    });

    // Lenis và ScrollTrigger dùng chung duy nhất GSAP ticker, không tạo RAF thứ hai.
    lenis.on("scroll", ScrollTrigger.update);
    const updateLenis = (time) => lenis.raf(time * 1000);
    gsap.ticker.add(updateLenis);
    gsap.ticker.lagSmoothing(0);

    // Cho phép menu, tìm kiếm và giỏ hàng tạm dừng quán tính khi khóa trang.
    window.luxuryScroll = {
        instance: lenis,
        start: () => lenis.start(),
        stop: () => lenis.stop()
    };

    window.addEventListener("load", () => ScrollTrigger.refresh(), { once: true });
    window.addEventListener("pageshow", () => lenis.start());
    window.addEventListener("pagehide", (event) => {
        if (event.persisted) {
            lenis.stop();
            return;
        }

        gsap.ticker.remove(updateLenis);
        lenis.destroy();
        delete window.luxuryScroll;
    });
})();
