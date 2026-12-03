(() => {
    "use strict";
    const body = document.body;
    const nutMo = document.querySelector("[data-mo-menu]");
    const nutDong = document.querySelector("[data-dong-menu]");
    const dongMenu = () => { body.classList.remove("hien-thanh-ben"); nutMo?.setAttribute("aria-expanded", "false"); };
    nutMo?.addEventListener("click", () => {
        const dangMo = body.classList.toggle("hien-thanh-ben");
        nutMo.setAttribute("aria-expanded", String(dangMo));
    });
    nutDong?.addEventListener("click", dongMenu);
    document.addEventListener("keydown", event => { if (event.key === "Escape") dongMenu(); });
    window.matchMedia("(min-width: 992px)").addEventListener("change", event => { if (event.matches) dongMenu(); });
    if (!window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
        body.classList.add("co-hieu-ung");
        requestAnimationFrame(() => requestAnimationFrame(() => body.classList.add("da-san-sang")));
    }
})();
