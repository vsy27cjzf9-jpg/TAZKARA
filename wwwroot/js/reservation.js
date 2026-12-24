



document.addEventListener("DOMContentLoaded", () => {

    const countdown = document.getElementById("reservationCountdown");
    const paymentButton = document.getElementById("paymentButton");
    const paymentForm = document.getElementById("paymentForm");
    const message = document.getElementById("reservationMessage");

    if (!countdown) return;

    const expiresAt = new Date(countdown.dataset.expiresAt).getTime();

    let isSubmitting = false;
    let isExpired = false;
    let timer = null;

    function updateCountdown() {

        const remaining = expiresAt - Date.now();

        if (!Number.isFinite(remaining) || remaining <= 0) {

            isExpired = true;

            countdown.textContent = "00:00";
            countdown.classList.add("expired");

            if (paymentButton) {
                paymentButton.disabled = true;
            }

            if (message) {
                message.textContent =
                    "Votre réservation a expiré. Veuillez effectuer une nouvelle réservation.";
            }

            if (timer !== null) {
                clearInterval(timer);
            }

            return;
        }

        const totalSeconds = Math.ceil(remaining / 1000);

        const minutes = Math.floor(totalSeconds / 60);
        const seconds = totalSeconds % 60;

        countdown.textContent =
            `${String(minutes).padStart(2, "0")}:${String(seconds).padStart(2, "0")}`;
    }

    if (paymentForm && paymentButton) {

        paymentForm.addEventListener("submit", (event) => {

            if (isSubmitting ||
                isExpired ||
                !Number.isFinite(expiresAt) ||
                Date.now() >= expiresAt) {

                event.preventDefault();
                updateCountdown();
                return;
            }

            isSubmitting = true;

            paymentButton.disabled = true;

            paymentButton.innerHTML = `
                <span class="payment-spinner"></span>
                Paiement en cours...
            `;

            paymentForm.setAttribute("aria-busy", "true");
        });
    }

    updateCountdown();

    if (!isExpired) {
        timer = setInterval(updateCountdown, 1000);
    }
});
