(() => {
    "use strict";
    // Shared by the floating widget and the consultation page.
    window.MyPhamChatProducts = {
        render(message, products) {
            message.querySelector(".chat-products")?.remove();
            if (!Array.isArray(products) || !products.length) return;
            const list = document.createElement("div");
            list.className = "chat-products";
            list.setAttribute("aria-label", "Sản phẩm được nhắc đến");
            for (const product of products.slice(0, 4)) {
                if (!product.url || !product.tenSanPham) continue;
                let url;
                try {
                    url = new URL(product.url, window.location.origin);
                } catch {
                    continue;
                }
                if (url.origin !== window.location.origin || !["http:", "https:"].includes(url.protocol)) continue;
                const link = document.createElement("a");
                link.className = "chat-product";
                link.href = url.href;
                // Keep the current chat open when viewing a product.
                link.target = "_blank";
                link.rel = "noopener";
                const name = document.createElement("strong");
                name.className = "chat-product__name";
                name.textContent = product.tenSanPham;
                const price = document.createElement("b");
                price.textContent = `${new Intl.NumberFormat("vi-VN").format(product.gia)}đ`;
                const action = document.createElement("small");
                action.textContent = "Xem sản phẩm ↗";
                link.append(name, price, action);
                list.appendChild(link);
            }
            if (list.childElementCount) message.appendChild(list);
        }
    };
})();
