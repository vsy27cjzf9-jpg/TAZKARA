
document.addEventListener("DOMContentLoaded", () => {

    const ticketOptions =
        document.querySelectorAll(".ticket-option");

    const totalQuantityElement =
        document.getElementById("totalQuantity");

    const totalPriceElement =
        document.getElementById("totalPrice");

    const reserveButton =
        document.getElementById("reserveButton");

    const reservationForm =
        document.getElementById("reservationForm");

    const reservationItems =
        document.getElementById("reservationItems");

    let isSubmitting = false;

    const currencyFormatter = new Intl.NumberFormat("fr-MA", {
        minimumFractionDigits: 0,
        maximumFractionDigits: 2
    });

    function updateSummary() {

        let totalQuantity = 0;
        let totalPriceInCentimes = 0;

        ticketOptions.forEach(option => {

            const input =
                option.querySelector(".ticket-quantity");

            const quantity = Number(input.value);

            const priceInCentimes =
                Math.round(Number(option.dataset.price) * 100);

            totalQuantity += quantity;

            totalPriceInCentimes +=
                quantity * priceInCentimes;

            option.classList.toggle(
                "selected",
                quantity > 0
            );
        });

        totalQuantityElement.textContent = totalQuantity;

        totalPriceElement.textContent =
            currencyFormatter.format(
                totalPriceInCentimes / 100
            ) + " DH";

        if (reserveButton) {
            reserveButton.disabled =
                totalQuantity === 0 || isSubmitting;
        }
    }

    ticketOptions.forEach(option => {

        const minusButton =
            option.querySelector(".quantity-minus");

        const plusButton =
            option.querySelector(".quantity-plus");

        const input =
            option.querySelector(".ticket-quantity");

        const maxQuantity =
            Math.max(0, Number(input.max));

        function updateControls() {

            const quantity = Number(input.value);

            minusButton.disabled =
                quantity <= 0 || isSubmitting;

            plusButton.disabled =
                quantity >= maxQuantity || isSubmitting;

            updateSummary();
        }

        plusButton.addEventListener("click", () => {

            const quantity = Number(input.value);

            if (!isSubmitting && quantity < maxQuantity) {
                input.value = quantity + 1;
            }

            updateControls();
        });

        minusButton.addEventListener("click", () => {

            const quantity = Number(input.value);

            if (!isSubmitting && quantity > 0) {
                input.value = quantity - 1;
            }

            updateControls();
        });

        updateControls();
    });

    function createHiddenInput(name, value) {

        const input = document.createElement("input");

        input.type = "hidden";
        input.name = name;
        input.value = value;

        return input;
    }

    if (reservationForm && reservationItems) {

        reservationForm.addEventListener("submit", event => {

            if (isSubmitting) {
                event.preventDefault();
                return;
            }

            reservationItems.replaceChildren();

            let index = 0;

            ticketOptions.forEach(option => {

                const quantity = Number(
                    option.querySelector(".ticket-quantity").value
                );

                if (quantity > 0) {

                    reservationItems.appendChild(
                        createHiddenInput(
                            `Items[${index}].TicketTypeId`,
                            option.dataset.ticketId
                        )
                    );

                    reservationItems.appendChild(
                        createHiddenInput(
                            `Items[${index}].Quantity`,
                            quantity
                        )
                    );

                    index++;
                }
            });

            if (index === 0) {
                event.preventDefault();
                return;
            }

            isSubmitting = true;

            reserveButton.disabled = true;

            reserveButton.textContent =
                "Réservation en cours...";

            document.querySelectorAll(
                ".quantity-plus, .quantity-minus"
            ).forEach(button => {
                button.disabled = true;
            });
        });
    }

    updateSummary();
});

