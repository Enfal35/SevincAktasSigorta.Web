(() => {
    const initializePage = () => {
        const header = document.querySelector(".site-header");

        if (header) {
            let updateScheduled = false;

            const updateHeader = () => {
                header.classList.toggle(
                    "is-scrolled",
                    window.scrollY > 24
                );

                updateScheduled = false;
            };

            updateHeader();

            window.addEventListener("scroll", () => {
                if (updateScheduled) {
                    return;
                }

                updateScheduled = true;
                window.requestAnimationFrame(updateHeader);
            }, { passive: true });
        }

        const elements = document.querySelectorAll("[data-reveal]");
        const motionPreference = window.matchMedia(
            "(prefers-reduced-motion: reduce)"
        );

        if (motionPreference.matches ||
            !("IntersectionObserver" in window)) {
            return;
        }

        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) {
                    return;
                }

                entry.target.classList.remove("reveal-pending");
                observer.unobserve(entry.target);
            });
        }, {
            threshold: 0.12
        });

        elements.forEach((element) => {
            // İlk ekrandaki içerikleri gizlemiyoruz.
            if (element.getBoundingClientRect().top < window.innerHeight) {
                return;
            }

            element.classList.add("reveal-active", "reveal-pending");
            observer.observe(element);
        });

        motionPreference.addEventListener("change", (event) => {
            if (!event.matches) {
                return;
            }

            observer.disconnect();

            elements.forEach((element) => {
                element.classList.remove(
                    "reveal-pending",
                    "reveal-active"
                );
            });
        });
    };

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            initializePage,
            { once: true }
        );
    } else {
        initializePage();
    }
})();

(() => {
    const initializeCatalog = () => {
        const grid = document.getElementById("catalog-grid");
        const filters = document.querySelector(".catalog-filters");
        const status = document.getElementById("catalog-status");

        if (!grid || !filters) {
            return;
        }

        const buttons = filters.querySelectorAll(
            "[data-category-filter]"
        );

        const products = grid.querySelectorAll(
            "[data-product-category]"
        );

        filters.hidden = false;

        buttons.forEach((button) => {
            button.addEventListener("click", () => {
                const selectedCategory =
                    button.dataset.categoryFilter;

                buttons.forEach((filterButton) => {
                    const isSelected = filterButton === button;

                    filterButton.classList.toggle(
                        "is-active",
                        isSelected
                    );

                    filterButton.setAttribute(
                        "aria-pressed",
                        String(isSelected)
                    );
                });

                let visibleCount = 0;

                products.forEach((product) => {
                    const isVisible =
                        selectedCategory === "all" ||
                        product.dataset.productCategory ===
                        selectedCategory;

                    product.hidden = !isVisible;

                    if (isVisible) {
                        visibleCount++;

                        // Filtreyle gösterilen kart hemen erişilebilir olsun.
                        const revealElement = product.querySelector(
                            "[data-reveal]"
                        );

                        revealElement?.classList.remove(
                            "reveal-pending"
                        );
                    }
                });

                if (status) {
                    status.textContent =
                        `${button.textContent.trim()}: ` +
                        `${visibleCount} sigorta ürünü gösteriliyor.`;
                }
            });
        });
    };

    if (document.readyState === "loading") {
        document.addEventListener(
            "DOMContentLoaded",
            initializeCatalog,
            { once: true }
        );
    } else {
        initializeCatalog();
    }
})();



