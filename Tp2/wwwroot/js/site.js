// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {
    var sidebar = document.getElementById("sidebar");
    var mainContent = document.getElementById("mainContent");
    var toggleButton = document.getElementById("toggleMenu");
    // Gérer l'affichage du menu au clic
    toggleButton.addEventListener("click", function () {
        if (sidebar.style.display === "none") {
            sidebar.style.display = "block";
            mainContent.classList.remove("col-md-12");
            mainContent.classList.add("col-md-10");
        } else {
            sidebar.style.display = "none";
            mainContent.classList.remove("col-md-10");
            mainContent.classList.add("col-md-12");
        }
    });
});

document.addEventListener("DOMContentLoaded", function () {
    const minRange = document.getElementById("minPrice");
    const maxRange = document.getElementById("maxPrice");
    const minInput = document.getElementById("minValue");
    const maxInput = document.getElementById("maxValue");

    // Synchronisation sliders <-> inputs
    minRange.addEventListener("input", function () {
        if (parseInt(minRange.value) > parseInt(maxRange.value)) {
            minRange.value = maxRange.value;
        }
        minInput.value = minRange.value;
    });

    maxRange.addEventListener("input", function () {
        if (parseInt(maxRange.value) < parseInt(minRange.value)) {
            maxRange.value = minRange.value;
        }
        maxInput.value = maxRange.value;
    });

    minInput.addEventListener("change", function () {
        minRange.value = minInput.value;
    });
    maxInput.addEventListener("change", function () {
        maxRange.value = maxInput.value;
    });

    // Filtrer les produits
    document.getElementById("applyFilter").addEventListener("click", function () {
        const min = minInput.value;
        const max = maxInput.value;
        window.location.href = `/Product/Index?minPrice=${min}&maxPrice=${max}`;
    });
});

