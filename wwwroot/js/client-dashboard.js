


document.addEventListener("DOMContentLoaded", () => {

    function initializeFilters(containerId, itemSelector) {

        const container = document.getElementById(containerId);

        if (!container) return;

        const buttons = container.querySelectorAll(".filter-button");
        const items = document.querySelectorAll(itemSelector);

        buttons.forEach(button => {
            button.setAttribute(
                "aria-pressed",
                button.classList.contains("active").toString()
            );

            button.addEventListener("click", () => {

                const filter = button.dataset.filter;

                buttons.forEach(btn => {
                    btn.classList.remove("active");
                    btn.setAttribute("aria-pressed", "false");
                });

                button.classList.add("active");
                button.setAttribute("aria-pressed", "true");

                items.forEach(item => {

                    const matches =
                        filter === "all" ||
                        item.dataset.status === filter;

                    item.hidden = !matches;
                });
            });
        });
    }

    initializeFilters(
        "reservationFilters",
        ".dashboard-reservation"
    );

    initializeFilters(
        "ticketFilters",
        ".dashboard-ticket"
    );
});
