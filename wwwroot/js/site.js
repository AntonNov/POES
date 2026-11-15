// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(function () {
    const root = document.documentElement;
    const button = document.getElementById('themeToggle');
    const icon = document.getElementById('themeIcon');

    function currentTheme() {
        return root.getAttribute('data-bs-theme') === 'light' ? 'light' : 'dark';
    }

    function updateIcon(theme) {
        if (icon) {
            icon.className = theme === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-stars-fill';
        }
    }

    updateIcon(currentTheme());

    if (button) {
        button.addEventListener('click', function () {
            const next = currentTheme() === 'dark' ? 'light' : 'dark';
            root.setAttribute('data-bs-theme', next);
            localStorage.setItem('theme', next);
            updateIcon(next);
            window.dispatchEvent(new CustomEvent('themechange', { detail: { theme: next } }));
        });
    }
})();

// Сервер принимает десятичную запятую (см. DecimalModelBinder), поэтому клиентская
// валидация jQuery тоже должна её пропускать — иначе форма редактирования блокируется.
document.addEventListener('DOMContentLoaded', function () {
    if (!window.jQuery || !window.jQuery.validator) {
        return;
    }

    const numberMethod = window.jQuery.validator.methods.number;
    window.jQuery.validator.methods.number = function (value, element) {
        const normalized = String(value).replace(',', '.');
        return numberMethod.call(this, normalized, element);
    };
});
