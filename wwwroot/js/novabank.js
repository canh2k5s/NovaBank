// NovaBank Interactive UI Helpers
document.addEventListener('DOMContentLoaded', () => {
    // Auto-dismiss server toasts
    document.querySelectorAll('.nb-toast').forEach((toast) => {
        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(20px)';
            toast.style.transition = 'all 0.3s ease';
            setTimeout(() => toast.remove(), 300);
        }, 4200);
    });

    // Mobile sidebar toggle
    const toggleBtn = document.getElementById('nbSidebarToggle');
    const sidebar = document.getElementById('nbSidebar');
    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', () => {
            sidebar.classList.toggle('open');
        });
    }
});

function nbShowToast(message, type = 'success') {
    let stack = document.querySelector('.nb-toast-stack');
    if (!stack) {
        stack = document.createElement('div');
        stack.className = 'nb-toast-stack';
        document.body.appendChild(stack);
    }
    const toast = document.createElement('div');
    toast.className = `nb-toast ${type}`;
    toast.innerHTML = `<i class="bi ${type === 'success' ? 'bi-check-circle-fill text-success' : 'bi-exclamation-triangle-fill text-danger'}"></i><span>${message}</span>`;
    stack.appendChild(toast);
    setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transition = 'opacity 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 3200);
}

function nbCopyText(text, label = 'Đã sao chép') {
    if (!navigator.clipboard) {
        nbShowToast(text, 'success');
        return;
    }
    navigator.clipboard.writeText(text).then(() => {
        nbShowToast(`${label}: ${text}`, 'success');
    });
}

function nbToggleCardNumber(btn) {
    const el = document.getElementById('nbCardNumberDisplay');
    const cvvEl = document.getElementById('nbCardCvvDisplay');
    if (!el) return;
    const isHidden = el.dataset.shown !== 'true';
    el.textContent = isHidden ? el.dataset.full : el.dataset.masked;
    el.dataset.shown = isHidden ? 'true' : 'false';
    if (cvvEl) {
        cvvEl.textContent = isHidden ? cvvEl.dataset.full : '•••';
    }
    if (btn) {
        btn.innerHTML = isHidden
            ? '<i class="bi bi-eye-slash me-1"></i>Ẩn số thẻ'
            : '<i class="bi bi-eye me-1"></i>Hiện số thẻ';
    }
}

function nbFillTransfer(accNum, holderName, bankName = 'NovaBank') {
    const accInput = document.getElementById('ToAccountNumber');
    const nameInput = document.getElementById('RecipientName');
    const bankInput = document.getElementById('BankName');
    if (accInput) accInput.value = accNum;
    if (nameInput) nameInput.value = holderName;
    if (bankInput) bankInput.value = bankName;
    nbShowToast(`Đã chọn người nhận: ${holderName}`, 'success');
}

function nbSetAmount(amount) {
    const input = document.getElementById('Amount');
    if (input) {
        input.value = amount;
        input.focus();
    }
}
