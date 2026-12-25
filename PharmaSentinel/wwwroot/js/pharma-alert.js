/* ==========================================================================
   PHARMA-ALERT ENGINE v2.2: ZERO-TIMER FOR CONFIRMATIONS & SAFE LIFECYCLE
   ========================================================================== */

const PharmaAlert = (function () {
    let alertContainer = null;
    let countdownInterval = null;
    let remainingTime = 5000;
    let isPaused = false;
    let currentOnConfirmCallback = null;
    let currentOnCancelCallback = null;

    function initDOM() {
        if (alertContainer) return;

        alertContainer = document.createElement("div");
        alertContainer.id = "pharmaAlertOverlay";
        alertContainer.className = "pharma-alert-overlay";
        alertContainer.innerHTML = `
            <div class="pharma-alert-box" id="pharmaAlertBox">
                <div class="pharma-alert-icon-wrapper" id="pharmaAlertIconWrap">
                    <i id="pharmaAlertIcon" class="bi"></i>
                </div>
                <h5 class="pharma-alert-title" id="pharmaAlertTitle">Pemberitahuan</h5>
                <p class="pharma-alert-message" id="pharmaAlertMessage">Pesan sistem...</p>

                <!-- WIDGET TIMER: HANYA MUNCUL DI NOTIFIKASI BIASA (DISEMBUNYIKAN DI KONFIRMASI) -->
                <div class="pharma-alert-countdown-widget mb-4" id="pharmaAlertTimerWidget">
                    <div class="d-flex justify-content-between align-items-center mb-2 px-1">
                        <span class="small text-muted" id="pharmaAlertTimerText">
                            Menutup otomatis dalam <b id="pharmaAlertSeconds">5.0s</b>
                        </span>
                        <button type="button" class="btn btn-sm pharma-alert-pause-btn" id="pharmaAlertPauseBtn" title="Klik untuk menjeda/melanjutkan hitungan mundur otomatis">
                            <i class="bi bi-pause-circle me-1"></i> Jeda Waktu
                        </button>
                    </div>
                    <div class="pharma-alert-progress-pill">
                        <div class="pharma-alert-progress-fill" id="pharmaAlertProgressBar"></div>
                    </div>
                </div>

                <div class="pharma-alert-actions" id="pharmaAlertActions">
                    <button type="button" class="btn pharma-alert-btn" id="pharmaAlertConfirmBtn">Mengerti</button>
                    <button type="button" class="btn btn-outline-secondary pharma-alert-btn-cancel" id="pharmaAlertCancelBtn" style="display: none;">Batal</button>
                </div>
            </div>
        `;
        document.body.appendChild(alertContainer);
    }

    function clearTimer() {
        if (countdownInterval) clearInterval(countdownInterval);
        countdownInterval = null;
    }

    function closeDialog(isActionConfirmed = false) {
        clearTimer();
        const overlay = document.getElementById("pharmaAlertOverlay");
        const box = document.getElementById("pharmaAlertBox");

        if (overlay) overlay.classList.remove("active");
        if (box) box.classList.remove("active");

        const onConfirm = currentOnConfirmCallback;
        const onCancel = currentOnCancelCallback;
        currentOnConfirmCallback = null;
        currentOnCancelCallback = null;

        if (isActionConfirmed) {
            if (typeof onConfirm === "function") onConfirm();
        } else {
            if (typeof onCancel === "function") onCancel();
        }
    }

    function showDialog({ type = "info", title = "", message = "", onConfirm = null, onCancel = null, isConfirm = false, duration = 5000 }) {
        initDOM();
        clearTimer();

        const overlay = document.getElementById("pharmaAlertOverlay");
        const box = document.getElementById("pharmaAlertBox");
        const iconWrap = document.getElementById("pharmaAlertIconWrap");
        const icon = document.getElementById("pharmaAlertIcon");
        const titleEl = document.getElementById("pharmaAlertTitle");
        const msgEl = document.getElementById("pharmaAlertMessage");
        const confirmBtn = document.getElementById("pharmaAlertConfirmBtn");
        const cancelBtn = document.getElementById("pharmaAlertCancelBtn");
        const timerWidget = document.getElementById("pharmaAlertTimerWidget");
        const progressBar = document.getElementById("pharmaAlertProgressBar");
        const pauseBtn = document.getElementById("pharmaAlertPauseBtn");
        const timerText = document.getElementById("pharmaAlertTimerText");
        const secondsEl = document.getElementById("pharmaAlertSeconds");

        currentOnConfirmCallback = onConfirm;
        currentOnCancelCallback = onCancel;
        remainingTime = duration;
        isPaused = false;

        // Reset Tombol Pause
        pauseBtn.innerHTML = `<i class="bi bi-pause-circle me-1"></i> Jeda Waktu`;
        pauseBtn.className = "btn btn-sm pharma-alert-pause-btn";
        progressBar.style.opacity = "1";
        progressBar.className = `pharma-alert-progress-fill bg-${type}`;

        // Ikon & Gaya
        iconWrap.className = `pharma-alert-icon-wrapper type-${type}`;
        confirmBtn.className = `btn pharma-alert-btn btn-${type}`;

        let defaultTitle = "Pemberitahuan Sistem";
        let iconClass = "bi-info-circle-fill";

        switch (type) {
            case "success":
                defaultTitle = "Operasi Berhasil";
                iconClass = "bi-check-circle-fill";
                break;
            case "warning":
                defaultTitle = "Peringatan Sistem";
                iconClass = "bi-exclamation-triangle-fill";
                break;
            case "error":
            case "danger":
                defaultTitle = "Validasi Gagal";
                iconClass = "bi-x-circle-fill";
                break;
            case "info":
                defaultTitle = "Informasi Sistem";
                iconClass = "bi-info-circle-fill";
                break;
        }

        titleEl.innerText = title || defaultTitle;
        msgEl.innerHTML = message;

        // ATURAN BAKU: JIKA INI KONFIRMASI (TINDAKAN BAHAYA), MATIKAN TIMER 100%!
        if (isConfirm) {
            timerWidget.style.display = "none"; // HILANGKAN TOTAL WIDGET HITUNGAN MUNDUR
            cancelBtn.style.display = "inline-block";
            confirmBtn.innerText = "Lanjutkan";
        } else {
            timerWidget.style.display = "block"; // Munculkan hanya pada notifikasi informasi
            cancelBtn.style.display = "none";
            confirmBtn.innerText = "Mengerti";
        }

        icon.className = `bi ${iconClass} alert-spring-icon`;

        // Tombol Pause Manual
        pauseBtn.onclick = function (e) {
            e.stopPropagation();
            isPaused = !isPaused;
            if (isPaused) {
                pauseBtn.innerHTML = `<i class="bi bi-play-circle text-teal me-1"></i> Lanjutkan`;
                pauseBtn.classList.add("is-paused");
                progressBar.style.opacity = "0.35";
                timerText.innerHTML = `Hitung mundur dijeda: <b>${(remainingTime / 1000).toFixed(1)}s</b>`;
            } else {
                pauseBtn.innerHTML = `<i class="bi bi-pause-circle me-1"></i> Jeda Waktu`;
                pauseBtn.classList.remove("is-paused");
                progressBar.style.opacity = "1";
                timerText.innerHTML = `Menutup otomatis dalam <b id="pharmaAlertSeconds">${(remainingTime / 1000).toFixed(1)}s</b>`;
            }
        };

        // Tombol Klik
        confirmBtn.onclick = function () { closeDialog(true); };
        cancelBtn.onclick = function () { closeDialog(false); };

        overlay.classList.add("active");
        setTimeout(() => box.classList.add("active"), 10);

        // HANYA JALANKAN HITUNG MUNDUR 5 DETIK JIKA BUKAN DIALOG KONFIRMASI
        if (!isConfirm) {
            const step = 50;
            progressBar.style.width = "100%";

            countdownInterval = setInterval(() => {
                if (!isPaused) {
                    remainingTime -= step;
                    const percentage = Math.max(0, (remainingTime / duration) * 100);
                    progressBar.style.width = percentage + "%";

                    const secNode = document.getElementById("pharmaAlertSeconds");
                    if (secNode) {
                        secNode.innerText = (remainingTime / 1000).toFixed(1) + "s";
                    }

                    if (remainingTime <= 0) {
                        closeDialog(true); // Tutup notifikasi biasa saat waktu habis
                    }
                }
            }, step);
        }
    }

    return {
        success: (msg, title = "Operasi Berhasil", onConfirm = null) => 
            showDialog({ type: "success", title, message: msg, onConfirm, duration: 5000 }),
        warning: (msg, title = "Peringatan Sistem", onConfirm = null) => 
            showDialog({ type: "warning", title, message: msg, onConfirm, duration: 5000 }),
        error: (msg, title = "Validasi Gagal", onConfirm = null) => 
            showDialog({ type: "error", title, message: msg, onConfirm, duration: 5000 }),
        info: (msg, title = "Informasi Sistem", onConfirm = null) => 
            showDialog({ type: "info", title, message: msg, onConfirm, duration: 5000 }),
        // CONFIRM TIDAK MEMILIKI TIMER SAMA SEKALI
        confirm: (msg, title = "Konfirmasi Tindakan", onConfirm = null, onCancel = null) => 
            showDialog({ type: "warning", title, message: msg, onConfirm, onCancel, isConfirm: true })
    };
})();

/* OVERRIDE GLOBAL ALERT */
window.alert = function (message) {
    const text = String(message || "");
    const lower = text.toLowerCase();

    if (lower.includes("berhasil") || lower.includes("sukses") || lower.includes("sah") || lower.includes("selesai")) {
        PharmaAlert.success(text, "Operasi Berhasil");
    } else if (lower.includes("kurang") || lower.includes("ditolak") || lower.includes("gagal") || lower.includes("kesalahan") || lower.includes("pelanggaran")) {
        PharmaAlert.error(text, "Validasi Gagal");
    } else if (lower.includes("peringatan") || lower.includes("stok") || lower.includes("kritis") || lower.includes("menipis")) {
        PharmaAlert.warning(text, "Peringatan Inventaris");
    } else {
        PharmaAlert.info(text, "Pemberitahuan Sistem");
    }
};