/* Theme Toggle — Dark / Light mode with localStorage persistence */
(function () {
    'use strict';

    const STORAGE_KEY = 'dp-theme';
    const html = document.documentElement;

    function getPreferred() {
        const saved = localStorage.getItem(STORAGE_KEY);
        if (saved === 'dark' || saved === 'light') return saved;
        return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    }

    function applyTheme(theme) {
        html.setAttribute('data-bs-theme', theme);
        localStorage.setItem(STORAGE_KEY, theme);
        // Update toggle button icon
        var btn = document.getElementById('themeToggleBtn');
        if (btn) {
            var icon = btn.querySelector('i');
            if (icon) {
                icon.className = theme === 'dark' ? 'bi bi-sun' : 'bi bi-moon-stars';
            }
        }
    }

    // Apply on load (before DOMContentLoaded to prevent flash)
    applyTheme(getPreferred());

    document.addEventListener('DOMContentLoaded', function () {
        var btn = document.getElementById('themeToggleBtn');
        if (btn) {
            btn.addEventListener('click', function () {
                var current = html.getAttribute('data-bs-theme') || 'light';
                applyTheme(current === 'dark' ? 'light' : 'dark');
            });
        }

        // Listen for OS preference changes
        window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', function (e) {
            if (!localStorage.getItem(STORAGE_KEY)) {
                applyTheme(e.matches ? 'dark' : 'light');
            }
        });
    });
})();
