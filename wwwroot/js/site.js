
document.addEventListener("DOMContentLoaded", function () {

    const mobileToggle = document.getElementById("mobileToggle");
    const navbarContent = document.getElementById("navbarContent");

    if (mobileToggle && navbarContent) {

        mobileToggle.addEventListener("click", function () {

            const isOpen = navbarContent.classList.toggle("active");

            mobileToggle.setAttribute(
                "aria-expanded",
                String(isOpen)
            );

            mobileToggle.innerHTML = isOpen
                ? '<i class="bi bi-x-lg"></i>'
                : '<i class="bi bi-list"></i>';

        });

    }

});
