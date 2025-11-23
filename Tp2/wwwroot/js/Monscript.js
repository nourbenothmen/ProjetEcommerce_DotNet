console.log("✅ Monscript.js chargé !");

// 💖 Ajouter à la wishlist
// 💖 Ajouter à la wishlist
$(document).on("click", ".add-to-wishlist", function (event) {
    event.preventDefault();
    let productId = $(this).data("id");

    $.ajax({
        url: '/Wishlist/Add',
        type: 'POST',
        data: { id: productId },
        success: function (response) {
            if (response.success) {
                Swal.fire({
                    icon: 'success',
                    title: 'Ajouté ❤️',
                    text: 'Produit ajouté à votre wishlist',
                    showConfirmButton: false,
                    timer: 2000
                });
            } else {
                Swal.fire({
                    icon: 'info',
                    title: 'Déjà présent',
                    text: 'Ce produit est déjà dans votre wishlist !',
                    showConfirmButton: false,
                    timer: 2000
                });
            }
        },
        error: function () {
            Swal.fire({
                icon: 'error',
                title: 'Erreur',
                text: 'Une erreur est survenue lors de l’ajout 😢'
            });
        }
    });
});


// 💔 Retirer de la wishlist
$(document).on("click", ".remove-from-wishlist", function (event) {
    event.preventDefault();
    console.log("💔 Retirer de la wishlist !");
    let productId = $(this).data("id");

    $.ajax({
        url: '/Wishlist/Remove',
        type: 'POST',
        data: { id: productId },
        success: function (response) {
            if (response.success) {
                $("#row-" + productId).fadeOut("slow", function () {
                    $(this).remove();
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Erreur',
                    text: 'Ce produit n’est pas dans votre wishlist !'
                });
            }
        },
        error: function () {
            Swal.fire({
                icon: 'error',
                title: 'Erreur',
                text: 'Erreur lors de la suppression !'
            });
        }
    });
});

// ➕ Ajouter quantité produit (panier)
$(document).on("click", ".PlusProducts", function (event) {
    event.preventDefault();
    var recordtoupdate = $(this).attr("data-id");
    if (recordtoupdate !== '') {
        $.post("/Panier/PlusProduct", { "id": recordtoupdate }, function (data) {
            if (data.ct == "1") {
                $('#totalapayer').text(data.Total);
                $("#quantite_" + recordtoupdate).text(data.Quatite);
                $("#rquantite_" + recordtoupdate).text(data.Quatite);
                $("#total_" + recordtoupdate).text(data.TotalRow);
                window.location.href = "/Panier";
            }
        });
    }
});

// ➖ Diminuer quantité produit (panier)
$(document).on("click", ".MinProducts", function (event) {
    event.preventDefault();
    var recordtoupdate = $(this).attr("data-id");
    if (recordtoupdate !== '') {
        $.post("/Panier/MinusProduct", { "id": recordtoupdate }, function (data) {
            if (data.ct == "1") {
                $('#totalapayer').text(data.Total);
                $("#quantite_" + recordtoupdate).text(data.Quatite);
                $("#rquantite_" + recordtoupdate).text(data.Quatite);
                $("#total_" + recordtoupdate).text(data.TotalRow);
                window.location.href = "/Panier";
            }
        });
    }
});

// ❌ Supprimer produit du panier
$(document).on("click", ".RemoveLink", function (event) {
    event.preventDefault();
    var recordtoupdate = $(this).attr("data-id");
    if (recordtoupdate != '') {
        $.post("/Panier/RemoveProduct", { "id": recordtoupdate },
            function (data) {
                $("#row-" + recordtoupdate).fadeOut('slow');
                $('#totalapayer').text(data.Total);
                window.location.href = "/Panier";
            });
    }
});
