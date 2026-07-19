document.addEventListener('DOMContentLoaded', function () {
    initTooltips();
    restoreDarkMode();
    window.addEventListener('scroll', handleScroll);
    const filterInputs = document.querySelectorAll('.filter-input');
    if (filterInputs.length) {
        filterInputs.forEach(function (input) {
            input.addEventListener('change', function () {
                applyProductFilter();
                updateFilterInputStyle(input);
            });
            updateFilterInputStyle(input);
        });
    }
});

function updateFilterInputStyle(input) {
    if (!input) return;
    if (input.value === '') {
        input.classList.add('default-selected');
    } else {
        input.classList.remove('default-selected');
    }
}

function initTooltips() {
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.forEach(function (tooltipTriggerEl) {
        new bootstrap.Tooltip(tooltipTriggerEl);
    });
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.forEach(function (popoverTriggerEl) {
        new bootstrap.Popover(popoverTriggerEl);
    });
}

function validateContact() {
    var form = document.getElementById('contactForm');
    var name = form.name.value.trim();
    var email = form.email.value.trim();
    var message = form.message.value.trim();
    var phone = form.phone.value.trim();
    if (!name || !email || !message) {
        showToast('Harap isi nama, email, dan pesan.');
        return false;
    }
    if (!/^[\w.%+-]+@[\w.-]+\.[A-Za-z]{2,}$/.test(email)) {
        showToast('Email tidak valid.');
        return false;
    }
    if (phone && !/^\d[\d\s+()-]{4,}$/.test(phone)) {
        showToast('Nomor telepon harus angka valid.');
        return false;
    }
    showToast('Pesan berhasil terkirim! Tim Sneakerid akan menghubungi Anda segera.');
    return true;
}

/* Lightweight toast for form feedback (non-blocking) */
function showToast(message, timeout) {
    timeout = timeout || 3500;
    var container = document.getElementById('toastContainer');
    if (!container) {
        container = document.createElement('div');
        container.id = 'toastContainer';
        container.style.position = 'fixed';
        container.style.right = '18px';
        container.style.top = '18px';
        container.style.zIndex = 1200;
        document.body.appendChild(container);
    }
    var toast = document.createElement('div');
    toast.className = 'toast-message';
    toast.style.background = 'rgba(3,27,56,0.96)';
    toast.style.color = '#eaf4ff';
    toast.style.padding = '0.6rem 0.9rem';
    toast.style.marginTop = '8px';
    toast.style.borderRadius = '6px';
    toast.style.boxShadow = '0 12px 30px rgba(2,10,30,0.45)';
    toast.innerText = message;
    container.appendChild(toast);
    setTimeout(function () {
        toast.style.transition = 'opacity 300ms ease, transform 300ms ease';
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(-8px)';
        setTimeout(function () { try { container.removeChild(toast); } catch (e) {} }, 320);
    }, timeout);
}

function applyProductFilter() {
    var category = document.getElementById('filterCategory') ? document.getElementById('filterCategory').value : '';
    var price = document.getElementById('filterPrice') ? document.getElementById('filterPrice').value : '';
    var cards = document.querySelectorAll('.product-card');
    cards.forEach(function (card) {
        var cardCategory = card.getAttribute('data-category');
        var cardPrice = parseInt(card.getAttribute('data-price'), 10);
        var isCategory = !category || category === cardCategory;
        var isPrice = true;
        if (price === 'budget') {
            isPrice = cardPrice <= 500000;
        } else if (price === 'mid') {
            isPrice = cardPrice > 500000 && cardPrice <= 1000000;
        } else if (price === 'premium') {
            isPrice = cardPrice > 1000000;
        }
        card.style.display = isCategory && isPrice ? 'block' : 'none';
    });
}

function updateCartQuantity(productId) {
    var qtyInput = document.getElementById('quantity-' + productId);
    var priceItem = parseInt(document.getElementById('price-' + productId).innerText.replace(/[^0-9]/g, ''), 10);
    if (!qtyInput) return;
    var quantity = parseInt(qtyInput.value, 10);
    if (quantity < 1) {
        quantity = 1;
        qtyInput.value = 1;
    }
    var totalItem = document.getElementById('total-' + productId);
    if (totalItem) {
        totalItem.innerText = 'Rp ' + (priceItem * quantity).toLocaleString('id-ID');
    }
    var grandTotal = 0;
    document.querySelectorAll('.cart-line-total').forEach(function (el) {
        grandTotal += parseInt(el.innerText.replace(/[^0-9]/g, ''), 10);
    });
    var totalField = document.getElementById('cartGrandTotal');
    if (totalField) {
        totalField.innerText = 'Rp ' + grandTotal.toLocaleString('id-ID');
    }
}

function confirmDeleteItem(productId) {
    var deleteBtn = document.getElementById('confirmDeleteBtn');
    if (!deleteBtn) return;
    deleteBtn.href = 'keranjang.php?action=remove&id=' + productId;
    var deleteModal = new bootstrap.Modal(document.getElementById('deleteConfirmModal'));
    deleteModal.show();
}

function updateDarkModeButton() {
    var btn = document.getElementById('themeToggleBtn');
    if (!btn) return;
    btn.innerHTML = document.body.classList.contains('dark-mode') ? '🌞 Mode Terang' : '🌙 Mode Gelap';
}

function toggleDarkMode() {
    document.body.classList.toggle('dark-mode');
    var enabled = document.body.classList.contains('dark-mode');
    localStorage.setItem('sepatuTheme', enabled ? 'dark' : 'light');
    updateDarkModeButton();
}

function restoreDarkMode() {
    var theme = localStorage.getItem('sepatuTheme');
    if (theme === 'dark') {
        document.body.classList.add('dark-mode');
    }
    updateDarkModeButton();
}

function handleScroll() {
    var button = document.getElementById('backToTop');
    if (!button) return;
    if (window.scrollY > 250) {
        button.style.display = 'block';
    } else {
        button.style.display = 'none';
    }
}

function scrollToTop() {
    window.scrollTo({ top: 0, behavior: 'smooth' });
}

function playAudio() {
    var audio = document.getElementById('storeAudio');
    if (audio) audio.play();
}

function pauseAudio() {
    var audio = document.getElementById('storeAudio');
    if (audio) audio.pause();
}

