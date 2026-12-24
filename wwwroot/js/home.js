
document.addEventListener("DOMContentLoaded", function () {

    const searchForm = document.getElementById("eventSearch");
    const searchName = document.getElementById("searchName");
    const searchCity = document.getElementById("searchCity");
    const searchCategory = document.getElementById("searchCategory");

    const eventCards = document.querySelectorAll(".event-card");
    const categoryCards = document.querySelectorAll(".category-card");

    const noResults = document.getElementById("noResults");
    const resetFilters = document.getElementById("resetFilters");

    function filterEvents() {

        const name = searchName.value.trim().toLowerCase();
        const city = searchCity.value;
        const category = searchCategory.value;

        let visibleCount = 0;

        eventCards.forEach(function (card) {

            const matchesName = card.dataset.name
                .toLowerCase()
                .includes(name);

            const matchesCity =
                city === "" || card.dataset.city === city;

            const matchesCategory =
                category === "" ||
                card.dataset.category === category;

            const visible =
                matchesName &&
                matchesCity &&
                matchesCategory;

            card.hidden = !visible;

            if (visible) {
                visibleCount++;
            }

        });

        noResults.hidden = visibleCount !== 0;

        categoryCards.forEach(function (card) {

            card.classList.toggle(
                "active",
                card.dataset.filter === category
            );

        });

    }

    searchForm.addEventListener("submit", function (event) {

        event.preventDefault();

        filterEvents();

        document.getElementById("events")
            .scrollIntoView({ behavior: "smooth" });

    });

    categoryCards.forEach(function (card) {

        card.addEventListener("click", function () {

            searchForm.reset();

            searchCategory.value = card.dataset.filter;

            filterEvents();

            document.getElementById("events")
                .scrollIntoView({ behavior: "smooth" });

        });

    });

    resetFilters.addEventListener("click", function () {

        searchForm.reset();

        filterEvents();

    });

});
