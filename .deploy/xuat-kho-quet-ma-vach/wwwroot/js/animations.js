(() => {
    "use strict";

    const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    if (reduceMotion || !window.gsap || !window.ScrollTrigger) return;
    const compactMotion = window.matchMedia("(max-width: 767px), (hover: none) and (pointer: coarse)").matches;

    gsap.registerPlugin(ScrollTrigger);
    const context = gsap.context(() => {
        const revealText = (element) => {
            if (!element || element.dataset.textRevealReady === "true") return [];
            element.dataset.textRevealReady = "true";
            const innerSpans = [];

            const wrapNode = (node) => {
                if (node.nodeType === Node.TEXT_NODE) {
                    const parts = node.textContent.split(/(\s+)/);
                    const fragment = document.createDocumentFragment();
                    parts.forEach((part) => {
                        if (!part) return;
                        if (/^\s+$/.test(part)) {
                            fragment.appendChild(document.createTextNode(part));
                            return;
                        }

                        const word = document.createElement("span");
                        const inner = document.createElement("span");
                        word.className = "text-reveal__word";
                        inner.className = "text-reveal__word-inner";
                        inner.textContent = part;
                        word.appendChild(inner);
                        fragment.appendChild(word);
                        innerSpans.push(inner);
                    });
                    node.replaceWith(fragment);
                    return;
                }

                if (node.nodeType !== Node.ELEMENT_NODE || ["SCRIPT", "STYLE", "IMG", "SVG"].includes(node.tagName)) return;
                [...node.childNodes].forEach(wrapNode);
            };

            [...element.childNodes].forEach(wrapNode);
            return innerSpans;
        };
        const replayOnScroll = (trigger, timeline, start = "top 88%") => {
            ScrollTrigger.create({
                trigger,
                start,
                onEnter: () => timeline.restart(),
                onEnterBack: () => timeline.restart()
            });
        };
        if (document.querySelector(".lux-hero")) {
            gsap.timeline({ defaults: { ease: "power3.out" } })
                .from(".hero-kicker", { y: 18, autoAlpha: 0, duration: .8 })
                .from(".hero-title .reveal-line > span", { yPercent: 110, duration: 1.25, stagger: .12 }, "-=.45")
                .from(".hero-product-wrap", { y: 60, rotation: 4, autoAlpha: 0, duration: 1.4 }, "-=1.05")
                .from(".hero-bottom", { y: 20, autoAlpha: 0, duration: .8 }, "-=.55");
        }

        const homePage = document.body.classList.contains("home-page");
        if (homePage) {
            gsap.utils.toArray([
                ".home-page section:not(.lux-hero) h2",
                ".home-page .concern-list strong",
                ".home-page .ingredient-list h3",
                ".home-page .journal-grid h3",
                ".home-page .newsletter-section label"
            ].join(",")).forEach((heading) => {
                const words = revealText(heading);
                if (!words.length) return;

                const timeline = gsap.timeline({ paused: true })
                    .fromTo(words, {
                        yPercent: 115,
                        rotation: 3.5,
                        autoAlpha: 0,
                        filter: "blur(8px)"
                    }, {
                        yPercent: 0,
                        rotation: 0,
                        autoAlpha: 1,
                        filter: "blur(0px)",
                        duration: 1.05,
                        stagger: { each: .045, from: "start" },
                        ease: "expo.out"
                    });

                replayOnScroll(heading, timeline, "top 88%");
                if (ScrollTrigger.isInViewport(heading, .15)) {
                    timeline.restart();
                }
            });

            gsap.utils.toArray([
                ".home-page section:not(.lux-hero) .section-number",
                ".home-page section:not(.lux-hero) p",
                ".home-page section:not(.lux-hero) .text-link",
                ".home-page section:not(.lux-hero) .editorial-button",
                ".home-page section:not(.lux-hero) small",
                ".home-page .story-copy li"
            ].join(",")).forEach((item, index) => {
                const timeline = gsap.timeline({ paused: true })
                    .fromTo(item, {
                        y: 26,
                        autoAlpha: 0,
                        filter: "blur(6px)"
                    }, {
                        y: 0,
                        autoAlpha: 1,
                        filter: "blur(0px)",
                        duration: .85,
                        delay: (index % 3) * .035,
                        ease: "power3.out"
                    });

                replayOnScroll(item, timeline, "top 93%");
                if (ScrollTrigger.isInViewport(item, .1)) {
                    timeline.restart();
                }
            });
        } else {
            gsap.utils.toArray(".display-heading, .mega-heading, [data-split-lines]").forEach((heading) => {
                gsap.from(heading, { y: 70, autoAlpha: 0, duration: 1.1, ease: "power3.out", scrollTrigger: { trigger: heading, start: "top 86%", once: true } });
            });
        }

        gsap.utils.toArray(".category-card, .editorial-product, .ingredient-list > div, .journal-grid > a").forEach((item, index) => {
            const timeline = gsap.timeline({ paused: true })
                .fromTo(item, {
                    y: 45,
                    autoAlpha: 0
                }, {
                    y: 0,
                    autoAlpha: 1,
                    duration: .9,
                    delay: (index % 4) * .06,
                    ease: "power3.out"
                });

            replayOnScroll(item, timeline, "top 92%");
            if (ScrollTrigger.isInViewport(item, .1)) {
                timeline.restart();
            }
        });
        if (!compactMotion) {
            gsap.utils.toArray("[data-parallax]").forEach((element) => {
                const amount = Number(element.dataset.parallax || 5);
                gsap.to(element, { yPercent: amount, ease: "none", scrollTrigger: { trigger: element, start: "top bottom", end: "bottom top", scrub: 1.1 } });
            });
        }

        const campaignImage = document.querySelector(".campaign-section > img");
        if (campaignImage && !compactMotion) gsap.to(campaignImage, { yPercent: -12, ease: "none", scrollTrigger: { trigger: ".campaign-section", start: "top bottom", end: "bottom top", scrub: true } });

        const horizontalSection = document.querySelector("[data-horizontal-section]");
        const track = document.querySelector("[data-horizontal-track]");
        const desktop = window.matchMedia("(min-width: 768px)");
        if (horizontalSection && track && desktop.matches) {
            const distance = () => Math.max(0, track.scrollWidth - window.innerWidth * .62);
            gsap.to(track, { x: () => -distance(), ease: "none", scrollTrigger: { trigger: horizontalSection, start: "top top", end: "bottom bottom", scrub: 1, invalidateOnRefresh: true } });
        }
    });

    window.addEventListener("load", () => ScrollTrigger.refresh(), { once: true });
    window.addEventListener("pagehide", () => { context.revert(); ScrollTrigger.getAll().forEach((trigger) => trigger.kill()); }, { once: true });
})();
