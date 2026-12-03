(() => {
    "use strict";

    const body = document.body;
    const menu = document.querySelector("#mobileMenu");
    const menuToggle = document.querySelector("[data-menu-toggle]");
    const cart = document.querySelector("#cartDrawer");
    const search = document.querySelector("#searchPanel");
    const searchToggles = document.querySelectorAll("[data-search-toggle]");
    const overlay = document.querySelector("[data-overlay]");
    const cartToggles = document.querySelectorAll("[data-cart-toggle]");
    const accountMenu = document.querySelector("[data-account-menu]");
    const accountToggle = document.querySelector("[data-account-toggle]");
    const accountWrap = accountToggle?.closest(".account-menu-wrap");

    const setLock = (locked) => {
        body.classList.toggle("is-locked", locked);
        if (locked) window.luxuryScroll?.stop();
        else window.luxuryScroll?.start();
    };
    const closePanels = () => {
        menu?.classList.remove("is-open");
        cart?.classList.remove("is-open");
        search?.classList.remove("is-open");
        accountWrap?.classList.remove("is-open");
        overlay?.classList.remove("is-open");
        menuToggle?.classList.remove("is-active");
        menuToggle?.setAttribute("aria-expanded", "false");
        menuToggle?.setAttribute("aria-label", "Mở menu");
        cartToggles.forEach((button) => button.setAttribute("aria-expanded", "false"));
        searchToggles.forEach((button) => {
            button.setAttribute("aria-expanded", "false");
            button.setAttribute("aria-label", "Mở tìm kiếm");
        });
        menu?.setAttribute("aria-hidden", "true");
        cart?.setAttribute("aria-hidden", "true");
        search?.setAttribute("aria-hidden", "true");
        accountMenu?.setAttribute("aria-hidden", "true");
        accountToggle?.setAttribute("aria-expanded", "false");
        setLock(false);
    };

    accountToggle?.addEventListener("click", (event) => {
        event.stopPropagation();
        const willOpen = !accountWrap?.classList.contains("is-open");
        closePanels();
        if (!willOpen || !accountWrap || !accountMenu) return;
        accountWrap.classList.add("is-open");
        accountMenu.setAttribute("aria-hidden", "false");
        accountToggle.setAttribute("aria-expanded", "true");
    });

    accountMenu?.addEventListener("click", (event) => event.stopPropagation());
    accountMenu?.querySelectorAll("a").forEach((link) => link.addEventListener("click", closePanels));
    document.addEventListener("click", (event) => {
        if (accountWrap?.classList.contains("is-open") && !accountWrap.contains(event.target)) {
            closePanels();
        }
    });

    menuToggle?.addEventListener("click", () => {
        const willOpen = !menu?.classList.contains("is-open");
        closePanels();
        if (!willOpen || !menu) return;
        menu.classList.add("is-open");
        menuToggle.classList.add("is-active");
        menuToggle.setAttribute("aria-expanded", "true");
        menuToggle.setAttribute("aria-label", "Đóng menu");
        menu.setAttribute("aria-hidden", "false");
        setLock(true);
    });

    cartToggles.forEach((button) => button.addEventListener("click", () => {
        closePanels();
        cart?.classList.add("is-open");
        overlay?.classList.add("is-open");
        cart?.setAttribute("aria-hidden", "false");
        button.setAttribute("aria-expanded", "true");
        setLock(true);
    }));
    searchToggles.forEach((button) => button.addEventListener("click", () => {
        const willOpen = !search?.classList.contains("is-open");
        closePanels();
        if (!willOpen || !search) return;
        search.classList.add("is-open");
        overlay?.classList.add("is-open");
        search.setAttribute("aria-hidden", "false");
        button.setAttribute("aria-expanded", "true");
        button.setAttribute("aria-label", "Đóng tìm kiếm");
        setLock(true);
        window.setTimeout(() => search.querySelector("input")?.focus(), 350);
    }));
    document.querySelector("[data-cart-close]")?.addEventListener("click", closePanels);
    document.querySelector("[data-search-close]")?.addEventListener("click", closePanels);
    overlay?.addEventListener("click", closePanels);
    document.addEventListener("keydown", (event) => { if (event.key === "Escape") closePanels(); });
    menu?.querySelectorAll("a").forEach((link) => link.addEventListener("click", closePanels));

    let previousScroll = window.scrollY;
    const header = document.querySelector("[data-header]");
    window.addEventListener("scroll", () => {
        const current = window.scrollY;
        header?.classList.toggle("is-hidden", current > previousScroll && current > 160);
        previousScroll = current;
    }, { passive: true });

    const filterToggle = document.querySelector("[data-filter-toggle]");
    const filterPanel = document.querySelector("#filterPanel");
    filterToggle?.addEventListener("click", () => {
        const open = filterPanel?.classList.toggle("is-open") ?? false;
        filterToggle.setAttribute("aria-expanded", String(open));
        filterPanel?.setAttribute("aria-hidden", String(!open));
        filterToggle.textContent = open ? "Bộ lọc −" : "Bộ lọc +";
    });

    document.querySelector("[data-scroll-top]")?.addEventListener("click", () => window.scrollTo({ top: 0, behavior: "smooth" }));

    const reviews = [...document.querySelectorAll("[data-reviews] blockquote")];
    if (reviews.length) {
        const names = [["LINH", "Hà Nội · Da hỗn hợp"], ["MINH AN", "Sài Gòn · Da nhạy cảm"], ["THẢO", "Đà Nẵng · Da khô"]];
        let index = 0;
        const renderReview = (next) => {
            index = (next + reviews.length) % reviews.length;
            reviews.forEach((review, i) => review.classList.toggle("is-active", i === index));
            const current = document.querySelector("[data-review-current]");
            const name = document.querySelector("[data-review-name]");
            const place = document.querySelector("[data-review-place]");
            if (current) current.textContent = String(index + 1).padStart(2, "0");
            if (name) name.textContent = names[index][0];
            if (place) place.textContent = names[index][1];
        };
        document.querySelector("[data-review-prev]")?.addEventListener("click", () => renderReview(index - 1));
        document.querySelector("[data-review-next]")?.addEventListener("click", () => renderReview(index + 1));
    }

    const bannerSection = document.querySelector("[data-home-banners]");
    const banners = [...document.querySelectorAll("[data-home-banner]")];
    if (bannerSection && banners.length) {
        let bannerIndex = 0;
        bannerSection.classList.add("is-enhanced");
        const renderBanner = (next) => {
            bannerIndex = (next + banners.length) % banners.length;
            banners.forEach((banner, index) => {
                const active = index === bannerIndex;
                banner.classList.toggle("is-active", active);
                banner.setAttribute("aria-hidden", String(!active));
            });
            const current = bannerSection.querySelector("[data-banner-current]");
            if (current) current.textContent = String(bannerIndex + 1).padStart(2, "0");
        };
        bannerSection.querySelector("[data-banner-prev]")?.addEventListener("click", () => renderBanner(bannerIndex - 1));
        bannerSection.querySelector("[data-banner-next]")?.addEventListener("click", () => renderBanner(bannerIndex + 1));
    }

    document.querySelectorAll(".newsletter-form").forEach((form) => form.addEventListener("submit", (event) => {
        event.preventDefault();
        const button = form.querySelector("button");
        if (button) { button.textContent = "✓"; button.setAttribute("aria-label", "Đã đăng ký"); }
    }));

    const finePointer = window.matchMedia("(pointer:fine)").matches;
    const cursor = document.querySelector(".custom-cursor");
    if (finePointer && cursor) {
        const label = cursor.querySelector("span");
        window.addEventListener("mousemove", (event) => {
            cursor.style.left = `${event.clientX}px`;
            cursor.style.top = `${event.clientY}px`;
            cursor.classList.add("is-visible");
        });
        document.querySelectorAll("[data-cursor], a, button").forEach((element) => {
            element.addEventListener("mouseenter", () => {
                cursor.classList.add("is-active");
                if (label) label.textContent = element.dataset.cursor || "ĐI";
            });
            element.addEventListener("mouseleave", () => {
                cursor.classList.remove("is-active");
                if (label) label.textContent = "";
            });
        });
    }
})();
