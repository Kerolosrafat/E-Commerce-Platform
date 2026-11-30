document.addEventListener('DOMContentLoaded', function () {
    initKeyboardShortcuts();
    initLiveSearch();
    initCartHandlers();
    initWishlistHandlers();
    initDataTables();
    syncBadgesOnLoad();
    restoreWishlistHearts();
});

// 1. Keyboard Shortcuts (⌘K or Ctrl+K to search)
function initKeyboardShortcuts() {
    const searchInput = document.getElementById('globalSearchInput');
    if (!searchInput) return;

    document.addEventListener('keydown', function (e) {
        if ((e.metaKey || e.ctrlKey) && e.key === 'k') {
            e.preventDefault();
            searchInput.focus();
            searchInput.select();
        }
        if (e.key === 'Escape' && document.activeElement === searchInput) {
            hideLiveSearchDropdown();
        }
    });
}

// 2. Live Search Dropdown
function initLiveSearch() {
    const searchInput = document.getElementById('globalSearchInput');
    const dropdown = document.getElementById('liveSearchDropdown');
    if (!searchInput || !dropdown) return;

    let debounceTimer;

    searchInput.addEventListener('input', function () {
        clearTimeout(debounceTimer);
        const term = this.value.trim();

        if (term.length < 2) {
            hideLiveSearchDropdown();
            return;
        }

        debounceTimer = setTimeout(() => {
            fetch(`/Catalog/LiveSearch?term=${encodeURIComponent(term)}`)
                .then(res => res.json())
                .then(items => {
                    renderLiveSearchResults(items, term);
                })
                .catch(err => {
                    console.error('Live search error:', err);
                });
        }, 220);
    });

    document.addEventListener('click', function (e) {
        if (!searchInput.contains(e.target) && !dropdown.contains(e.target)) {
            hideLiveSearchDropdown();
        }
    });
}

function renderLiveSearchResults(items, term) {
    const dropdown = document.getElementById('liveSearchDropdown');
    if (!dropdown) return;

    if (!items || items.length === 0) {
        dropdown.innerHTML = `
            <div class="p-3 text-center text-muted small">
                <i class="bi bi-journal-x fs-4 d-block mb-1"></i>
                No folios matching "<strong>${escapeHtml(term)}</strong>" found in archive.
            </div>`;
        dropdown.style.display = 'block';
        return;
    }

    let html = '<div class="list-group list-group-flush">';
    items.forEach(item => {
        html += `
            <a href="/Catalog/Details/${item.id}" class="list-group-item list-group-item-action d-flex align-items-center gap-3 py-2 px-3">
                <img src="${item.imageUrl}" alt="${escapeHtml(item.name)}" style="width: 36px; height: 50px; object-fit: cover; border-radius: 3px;" onerror="this.onerror=null;this.src='/images/books/default-book-cover.svg';" />
                <div class="flex-grow-1 overflow-hidden">
                    <div class="fw-semibold text-truncate text-dark" style="font-family: 'Playfair Display', serif;">${escapeHtml(item.name)}</div>
                    <div class="small text-muted text-truncate">${escapeHtml(item.author)} • <span class="fst-italic">${escapeHtml(item.binding)}</span></div>
                </div>
                <div class="fw-bold text-primary">${item.price}</div>
            </a>`;
    });
    html += `
        <a href="/Catalog?Search=${encodeURIComponent(term)}" class="list-group-item list-group-item-action text-center small fw-semibold text-primary py-2 bg-light">
            View all matching folios in catalog <i class="bi bi-arrow-right ms-1"></i>
        </a>
    </div>`;

    dropdown.innerHTML = html;
    dropdown.style.display = 'block';
}

function hideLiveSearchDropdown() {
    const dropdown = document.getElementById('liveSearchDropdown');
    if (dropdown) dropdown.style.display = 'none';
}

// 3. Shopping Bag / Cart Handlers
function initCartHandlers() {
    // Quantity increment/decrement buttons
    document.querySelectorAll('.btn-cart-qty').forEach(btn => {
        btn.addEventListener('click', function () {
            const productId = parseInt(this.getAttribute('data-product-id'));
            const delta = parseInt(this.getAttribute('data-delta'));
            const input = document.querySelector(`.cart-qty-input[data-product-id="${productId}"]`);
            if (!input) return;

            const stock = parseInt(input.getAttribute('max')) || Infinity;
            let currentQty = parseInt(input.value) || 1;
            let newQty = currentQty + delta;
            if (newQty < 1) newQty = 1;

            if (delta > 0 && newQty > stock) {
                showToast(`Maximum available stock reached (${stock} units available). No more units of this quantity are available.`, 'danger');
                return;
            }

            updateCartQuantity(productId, newQty, input);
        });
    });

    // Direct input on quantity
    document.querySelectorAll('.cart-qty-input').forEach(input => {
        input.addEventListener('change', function () {
            const productId = parseInt(this.getAttribute('data-product-id'));
            const stock = parseInt(this.getAttribute('max')) || Infinity;
            let qty = parseInt(this.value) || 1;
            if (qty < 1) qty = 1;
            if (qty > stock) {
                qty = stock;
                this.value = stock;
                showToast(`Maximum available stock reached (${stock} units available). No more units of this quantity are available.`, 'danger');
            }
            updateCartQuantity(productId, qty, this);
        });
    });

    // Complimentary bookmark toggle
    const bookmarkCheck = document.getElementById('complimentaryBookmarkToggle');
    if (bookmarkCheck) {
        bookmarkCheck.addEventListener('change', function () {
            fetch('/Cart/ToggleBookmark', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: `enabled=${this.checked}`
            })
            .then(res => res.json())
            .then(data => {
                showToast(data.message, 'info');
            });
        });
    }

    // Voucher form
    const voucherBtn = document.getElementById('applyVoucherBtn');
    if (voucherBtn) {
        voucherBtn.addEventListener('click', function () {
            const codeInput = document.getElementById('voucherCodeInput');
            if (!codeInput) return;
            const code = codeInput.value.trim();

            fetch('/Cart/ApplyVoucher', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: `voucherCode=${encodeURIComponent(code)}`
            })
            .then(res => res.json())
            .then(data => {
                showToast(data.message, data.discountAmount > 0 ? 'success' : 'danger');
                if (data.discountAmount > 0) {
                    location.reload();
                }
            });
        });
    }
}

function updateCartQuantity(productId, qty, inputElement) {
    fetch('/Cart/UpdateQuantity', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify({ productId: productId, quantity: qty })
    })
    .then(res => res.json())
    .then(data => {
        if (data.success) {
            inputElement.value = data.itemQuantity !== undefined ? data.itemQuantity : qty;
            const lineTotalEl = document.querySelector(`.line-total[data-product-id="${productId}"]`);
            if (lineTotalEl) lineTotalEl.textContent = `£${data.lineTotal.toFixed(2)}`;

            if (data.itemQuantity !== undefined && data.stockAvailable !== undefined) {
                const incBtn = document.querySelector(`.btn-cart-qty[data-product-id="${productId}"][data-delta="1"]`);
                if (incBtn) incBtn.disabled = data.itemQuantity >= data.stockAvailable;
                inputElement.setAttribute('max', data.stockAvailable);
            }

            updateLedgerTotals(data);
            updateNavbarBadges(data.cartCount, data.subtotal);
            showToast('Bag quantities updated.', 'success');
        } else {
            if (data.itemQuantity !== undefined) {
                inputElement.value = data.itemQuantity;
            }
            if (data.stockAvailable !== undefined) {
                const incBtn = document.querySelector(`.btn-cart-qty[data-product-id="${productId}"][data-delta="1"]`);
                if (incBtn) incBtn.disabled = data.itemQuantity >= data.stockAvailable;
                inputElement.setAttribute('max', data.stockAvailable);
            }
            showToast(data.message || 'Could not update quantity.', 'danger');
        }
    })
    .catch(err => console.error('Cart update error:', err));
}

function updateLedgerTotals(data) {
    const subtotalEl = document.getElementById('ledgerSubtotal');
    const taxEl = document.getElementById('ledgerTax');
    const shippingEl = document.getElementById('ledgerShipping');
    const discountEl = document.getElementById('ledgerDiscount');
    const grandTotalEl = document.getElementById('ledgerGrandTotal');

    if (subtotalEl) subtotalEl.textContent = `£${data.subtotal.toFixed(2)}`;
    if (taxEl) taxEl.textContent = `£${data.taxAmount.toFixed(2)}`;
    if (shippingEl) shippingEl.textContent = data.shippingFee === 0 ? 'FREE' : `£${data.shippingFee.toFixed(2)}`;
    if (discountEl && data.discountAmount > 0) discountEl.textContent = `-£${data.discountAmount.toFixed(2)}`;
    if (grandTotalEl) grandTotalEl.textContent = `£${data.grandTotal.toFixed(2)}`;
}

// 4. Wishlist Toggle Handlers
function initWishlistHandlers() {
    document.querySelectorAll('.btn-wishlist-toggle').forEach(btn => {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();

            const productId = parseInt(this.getAttribute('data-product-id'));
            const heartIcon = this.querySelector('i');

            fetch('/Wishlist/ToggleAjax', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: `productId=${productId}`
            })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    if (data.isInWishlist) {
                        this.classList.add('active');
                        if (heartIcon) heartIcon.className = 'bi bi-heart-fill';
                    } else {
                        this.classList.remove('active');
                        if (heartIcon) heartIcon.className = 'bi bi-heart';
                    }
                    updateWishlistBadge(data.wishlistCount);
                    showToast(data.message, data.isInWishlist ? 'success' : 'info');
                }
            })
            .catch(err => console.error('Wishlist toggle error:', err));
        });
    });
}

function updateWishlistBadge(count) {
    const badge = document.getElementById('navbarWishlistBadge');
    if (badge) {
        badge.textContent = count;
        badge.style.display = count > 0 ? 'inline-block' : 'none';
    }
}

function updateNavbarBadges(cartCount, subtotal) {
    const countBadge = document.getElementById('navbarCartCount');
    const subtotalBadge = document.getElementById('navbarCartSubtotal');
    if (countBadge) countBadge.textContent = cartCount;
    if (subtotalBadge) subtotalBadge.textContent = `£${subtotal.toFixed(2)}`;
}

// Global Toast Notifications
function showToast(message, type = 'info') {
    let container = document.getElementById('bookitoToastContainer');
    if (!container) {
        container = document.createElement('div');
        container.id = 'bookitoToastContainer';
        container.className = 'bookito-toast toast-container';
        document.body.appendChild(container);
    }

    const toastId = 'toast-' + Date.now();
    const bgClass = type === 'success' ? 'bg-success text-white' : (type === 'danger' ? 'bg-danger text-white' : 'bg-primary text-white');
    const icon = type === 'success' ? 'bi-check-circle-fill' : (type === 'danger' ? 'bi-exclamation-octagon-fill' : 'bi-info-circle-fill');

    const toastHtml = `
        <div id="${toastId}" class="toast align-items-center ${bgClass} border-0 shadow-lg mb-2" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="d-flex">
                <div class="toast-body d-flex align-items-center gap-2 fw-semibold">
                    <i class="bi ${icon} fs-5"></i>
                    <span>${escapeHtml(message)}</span>
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
        </div>`;

    container.insertAdjacentHTML('beforeend', toastHtml);
    const toastEl = document.getElementById(toastId);
    if (typeof bootstrap !== 'undefined' && bootstrap.Toast) {
        const bsToast = new bootstrap.Toast(toastEl, { delay: 3500 });
        bsToast.show();
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    } else {
        setTimeout(() => toastEl.remove(), 3500);
    }
}

// Utility: escape HTML
function escapeHtml(string) {
    if (!string) return '';
    return String(string).replace(/[&<>"'`=\/]/g, function (s) {
        return {
            '&': '&amp;',
            '<': '&lt;',
            '>': '&gt;',
            '"': '&quot;',
            "'": '&#39;',
            '/': '&#x2F;',
            '`': '&#x60;',
            '=': '&#x3D;'
        }[s];
    });
}

// 5. Initialize jQuery DataTables if present
function initDataTables() {
    if (typeof $ !== 'undefined' && $.fn.DataTable) {
        $('.bookito-datatable').each(function () {
            $(this).DataTable({
                responsive: true,
                language: {
                    search: "Search Archival Records:",
                    lengthMenu: "Show _MENU_ folios per folio leaf",
                    info: "Displaying _START_ to _END_ of _TOTAL_ folios",
                    paginate: {
                        first: "First",
                        last: "Last",
                        next: "Next →",
                        previous: "← Prev"
                    }
                }
            });
        });
    }
}

// 6. Sync navbar badges (cart count + wishlist count) on every page load
function syncBadgesOnLoad() {
    fetch('/Cart/GetCartCount')
        .then(r => r.json())
        .then(d => {
            if (d.count !== undefined) updateNavbarBadges(d.count, d.subtotal || 0);
        })
        .catch(() => {});

    fetch('/Wishlist/GetWishlistCount')
        .then(r => r.json())
        .then(d => {
            if (d.count !== undefined) updateWishlistBadge(d.count);
        })
        .catch(() => {});
}

// 7. Restore heart icon state across page refresh
function restoreWishlistHearts() {
    const wishlistBtns = document.querySelectorAll('.btn-wishlist-toggle');
    if (wishlistBtns.length === 0) return;

    fetch('/Wishlist/GetWishlistedProductIds')
        .then(r => r.json())
        .then(data => {
            if (!data.productIds) return;
            wishlistBtns.forEach(btn => {
                const pid = parseInt(btn.getAttribute('data-product-id'));
                const icon = btn.querySelector('i');
                if (data.productIds.includes(pid)) {
                    btn.classList.add('active');
                    if (icon) icon.className = 'bi bi-heart-fill';
                } else {
                    btn.classList.remove('active');
                    if (icon) icon.className = 'bi bi-heart';
                }
            });
        })
        .catch(() => {});
}
