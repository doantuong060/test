document.addEventListener("DOMContentLoaded", function () {

    function showToast(message, type = "error") {
        const toast = document.getElementById("posToastDynamic");
        const icon = document.getElementById("posToastIcon");
        const msg = document.getElementById("posToastMsg");
        if (!toast) return;

        msg.textContent = message;
        toast.className = "pos-toast";
        if (type === "success") {
            toast.classList.add("pos-toast-success");
            icon.className = "fa-solid fa-circle-check";
        } else {
            toast.classList.add("pos-toast-error");
            icon.className = "fa-solid fa-circle-xmark";
        }

        toast.classList.add("show");

        clearTimeout(toast._hideTimer);
        toast._hideTimer = setTimeout(() => {
            toast.classList.remove("show");
        }, 3500);
    }

    const serverToast = document.getElementById("posToastServer");
    if (serverToast) {
        setTimeout(() => serverToast.classList.remove("show"), 4000);
    }

    const searchInput = document.getElementById("searchInput");
    if (searchInput) {
        let timeout = null;
        searchInput.addEventListener("input", function () {
            clearTimeout(timeout);
            timeout = setTimeout(() => {
                const form = document.getElementById("searchForm");
                if (form) form.submit();
            }, 500);
        });
    }

    const searchForm = document.getElementById('searchForm');
    const categorySelect = document.getElementById('categorySelect');

    if (searchForm && categorySelect) {
        categorySelect.addEventListener('change', function () {
            searchForm.submit();
        });

        const filterTags = document.querySelectorAll('.filter-tag');
        filterTags.forEach(tag => {
            tag.addEventListener('click', function (e) {
                e.preventDefault();
                const categoryName = this.getAttribute('data-category');
                categorySelect.value = categoryName;
                searchForm.submit();
            });
        });
    }

    const clearCartBtn = document.querySelector(".btn-clear-cart");
    if (clearCartBtn) {
        clearCartBtn.addEventListener("click", function (e) {
            if (!confirm("Bạn có chắc muốn xóa toàn bộ giỏ hàng?")) {
                e.preventDefault();
            }
        });
    }

    const btnOpenPayment = document.getElementById("btnOpenPayment");
    if (btnOpenPayment) {
        btnOpenPayment.addEventListener("click", function () {
            const cartCount = parseInt(this.getAttribute("data-cart-count")) || 0;

            if (cartCount === 0) {
                showToast("Giỏ hàng đang trống! Vui lòng thêm sản phẩm trước khi thanh toán.", "error");
                return;
            }

            const payModal = new bootstrap.Modal(document.getElementById("paymentModal"));
            payModal.show();
        });
    }

    const totalAmountEl = document.getElementById("modalTotalAmount");
    const customerCashInput = document.getElementById("customerCash");
    const changeAmountEl = document.getElementById("changeAmount");
    const btnConfirmPayment = document.getElementById("btnConfirmPayment");
    const checkoutForm = document.getElementById("checkoutForm");

    if (customerCashInput && changeAmountEl && totalAmountEl) {
        const recalc = () => {
            const total = parseInt(totalAmountEl.getAttribute("data-amount")) || 0;
            const cashGiven = parseInt(customerCashInput.value) || 0;
            const change = cashGiven - total;

            if (customerCashInput.value === "" || cashGiven === 0) {
                changeAmountEl.textContent = "0đ";
                changeAmountEl.style.color = "var(--primary)";
            } else if (change < 0) {
                changeAmountEl.textContent = "Thiếu " + Math.abs(change).toLocaleString('vi-VN') + "đ";
                changeAmountEl.style.color = "var(--danger)";
            } else {
                changeAmountEl.textContent = change.toLocaleString('vi-VN') + "đ";
                changeAmountEl.style.color = "var(--primary)";
            }
        };
        customerCashInput.addEventListener("input", recalc);
    }

    const paymentModal = document.getElementById("paymentModal");
    if (paymentModal) {
        paymentModal.addEventListener("show.bs.modal", () => {
            if (customerCashInput) customerCashInput.value = "";
            if (changeAmountEl) changeAmountEl.textContent = "0đ";
            document.querySelectorAll(".pay-method-btn").forEach(b => b.classList.remove("active"));
            const firstBtn = document.querySelector(".pay-method-btn[data-method='Tiền mặt']");
            if (firstBtn) firstBtn.classList.add("active");
        });
        paymentModal.addEventListener("shown.bs.modal", () => {
            if (customerCashInput) customerCashInput.focus();
        });
    }

    document.querySelectorAll(".pay-method-btn").forEach(btn => {
        btn.addEventListener("click", function () {
            document.querySelectorAll(".pay-method-btn").forEach(b => b.classList.remove("active"));
            this.classList.add("active");

            const hiddenInput = document.getElementById("phuongThucInput");
            if (hiddenInput) {
                hiddenInput.value = this.getAttribute("data-method");
            }
        });
    });

    if (btnConfirmPayment && checkoutForm) {
        btnConfirmPayment.addEventListener("click", function (e) {
            e.preventDefault();

            const ghiChuValue = document.getElementById("ghiChuThanhToan").value;
            document.getElementById("ghiChuInput").value = ghiChuValue;

            const total = parseInt(totalAmountEl?.getAttribute("data-amount")) || 0;
            const cashGiven = parseInt(customerCashInput?.value) || 0;
            const phuongThuc = document.getElementById("phuongThucInput")?.value || "TienMat";

            if (phuongThuc === "TienMat" && total > 0 && cashGiven < total) {
                showToast("Số tiền khách đưa chưa đủ!", "error");
                customerCashInput.focus();
                return;
            }

            btnConfirmPayment.disabled = true;
            btnConfirmPayment.innerHTML = `<i class="fa-solid fa-spinner fa-spin"></i> Đang xử lý...`;

            setTimeout(() => {
                checkoutForm.submit();
            }, 400);
        });
    }

    const forms = document.querySelectorAll("form");
    forms.forEach(form => {
        form.addEventListener("submit", function (e) {
            if (form.getAttribute("id") === "checkoutForm") return;

            if (!e.defaultPrevented) {
                const btn = form.querySelector('button[type="submit"]');
                if (btn) {
                    btn.disabled = true;
                    btn.innerHTML = `<i class="fa-solid fa-spinner fa-spin"></i> Đang xử lý...`;
                }
            }
        });
    });

    const productCards = document.querySelectorAll(".product-card");
    productCards.forEach(card => {
        card.addEventListener("mouseenter", function () {
            this.style.transform = "translateY(-4px)";
        });
        card.addEventListener("mouseleave", function () {
            this.style.transform = "translateY(0px)";
        });
    });

    const cartItems = document.querySelector(".cart-items");
    if (cartItems) {
        cartItems.addEventListener("scroll", function () {
            if (this.scrollTop > 0) {
                this.classList.add("scrolling");
            } else {
                this.classList.remove("scrolling");
            }
        });
    }

});