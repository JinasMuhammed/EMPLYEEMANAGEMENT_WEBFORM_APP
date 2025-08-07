document.addEventListener("DOMContentLoaded", () => {
    // Fullscreen toggle
    const fsBtn = document.getElementById("btnFullScreen");
    const fsIcon = fsBtn.querySelector("i");
    fsBtn.addEventListener("click", e => {
        e.preventDefault();
        const docEl = document.documentElement;
        if (!document.fullscreenElement) {
            (docEl.requestFullscreen ||
                docEl.webkitRequestFullscreen ||
                docEl.msRequestFullscreen).call(docEl);
        } else {
            (document.exitFullscreen ||
                document.webkitExitFullscreen ||
                document.msExitFullscreen).call(document);
        }
    });
    document.addEventListener("fullscreenchange", () => {
        const inFs = !!document.fullscreenElement;
        fsIcon.classList.toggle("fa-expand", !inFs);
        fsIcon.classList.toggle("fa-compress", inFs);
    });

    // Theme toggle
    const themeBtn = document.getElementById("btnTheme");
    themeBtn.addEventListener("click", e => {
        e.preventDefault();
        const html = document.documentElement;
        const current = html.getAttribute("data-bs-theme") || "light";
        const next = current === "light" ? "dark" : "light";
        html.setAttribute("data-bs-theme", next);
        document.cookie = `theme=${next};path=/`;
    });
});
