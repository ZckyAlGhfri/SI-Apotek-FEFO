/* ==========================================================================
   DYNAMIC ISLAND ENGINE: LOCALSTORAGE LOCK PERSISTENCE & SAFE MOBILE TAP
   ========================================================================== */
document.addEventListener("DOMContentLoaded", function () {
    const wrapper = document.querySelector(".island-outer-wrapper");
    const island = document.querySelector(".dynamic-island-nav");
    const lockBtn = document.getElementById("btnNavLock");
    const brandLink = document.querySelector(".island-brand");

    if (!wrapper || !island) return;

    let backdrop = document.querySelector(".island-mobile-backdrop");
    if (!backdrop) {
        backdrop = document.createElement("div");
        backdrop.className = "island-mobile-backdrop";
        document.body.appendChild(backdrop);
    }

    const isMobile = () => window.innerWidth < 992;
    let collapseTimer = null;

    let isLocked = localStorage.getItem("pharmasentinel_nav_locked") === "true";

    function applyLockState(animate = false) {
        const lockIcon = lockBtn ? lockBtn.querySelector(".lock-icon") : null;
        if (isLocked && !isMobile()) {
            if (lockBtn) lockBtn.classList.add("locked");
            wrapper.classList.add("is-locked");
            if (lockBtn) lockBtn.title = "Navbar Terkunci Permanen";
            if (lockIcon) {
                lockIcon.className = "bi bi-lock-fill lock-icon";
                if (animate) lockIcon.classList.add("lock-morph-spring");
            }
        } else {
            if (lockBtn) lockBtn.classList.remove("locked");
            wrapper.classList.remove("is-locked");
            if (lockBtn) lockBtn.title = "Kunci Tampilan Navbar";
            if (lockIcon) {
                lockIcon.className = "bi bi-unlock-fill lock-icon";
                if (animate) lockIcon.classList.add("lock-morph-spring");
            }
        }
    }

    applyLockState(false);

    wrapper.addEventListener("mouseenter", function () {
        if (isMobile()) return;
        clearTimeout(collapseTimer);
        wrapper.classList.add("is-expanded");
    });

    wrapper.addEventListener("mouseleave", function () {
        if (isMobile() || isLocked) return;
        collapseTimer = setTimeout(() => {
            wrapper.classList.remove("is-expanded");
        }, 400);
    });

    if (lockBtn) {
        lockBtn.addEventListener("click", function (e) {
            e.stopPropagation();
            isLocked = !isLocked;
            localStorage.setItem("pharmasentinel_nav_locked", isLocked ? "true" : "false");
            applyLockState(true);
        });
    }

    island.addEventListener("click", function (e) {
        if (!isMobile()) return;
        const isExpanded = wrapper.classList.contains("is-expanded");
        if (!isExpanded) {
            e.preventDefault();
            e.stopPropagation();
            wrapper.classList.add("is-expanded");
            backdrop.classList.add("active");
        }
    });

    if (brandLink) {
        brandLink.addEventListener("click", function (e) {
            if (isMobile() && !wrapper.classList.contains("is-expanded")) {
                e.preventDefault();
                e.stopPropagation();
                wrapper.classList.add("is-expanded");
                backdrop.classList.add("active");
            }
        });
    }

    backdrop.addEventListener("click", function () {
        wrapper.classList.remove("is-expanded");
        backdrop.classList.remove("active");
    });

    window.addEventListener("resize", function () {
        if (!isMobile()) {
            backdrop.classList.remove("active");
            applyLockState(false);
        } else {
            wrapper.classList.remove("is-locked");
        }
    });
});