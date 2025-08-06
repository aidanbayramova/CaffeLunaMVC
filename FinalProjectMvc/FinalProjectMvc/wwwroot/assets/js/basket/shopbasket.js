$(document).on("click", ".add-button", function (e) {
    e.preventDefault();

    // Məhsulun ID-sini .product-card içindən alırıq
    let id = $(this).closest(".product-card").attr("data-id");

    if (!id) {
        console.error("Məhsul ID-si tapılmadı.");
        return;
    }

    $.ajax({
        url: `/shop/addbasket?id=${id}`,
        type: "POST",
        success: function () {
            console.log("Məhsul səbətə əlavə olundu ✅");
            // Burada istəsən toastr və ya xüsusi animasiya da göstərə bilərsən
            showAddToBasketNotification();
        },
        error: function (xhr) {
            if (xhr.status === 401) {
                window.location.href = "/account/login";
            } else {
                console.error("Xəta baş verdi:", xhr.status, xhr.responseText);
            }
        }
    });
});

// İstəyə bağlı: səbətə əlavə olundu bildirişi
function showAddToBasketNotification() {
    let notification = document.createElement("div");
    notification.className = "wishlist-notification show";
    notification.innerText = "Məhsul səbətə əlavə olundu!";
    document.body.appendChild(notification);

    setTimeout(() => {
        notification.classList.remove("show");
        setTimeout(() => {
            notification.remove();
        }, 300);
    }, 2000);
}
