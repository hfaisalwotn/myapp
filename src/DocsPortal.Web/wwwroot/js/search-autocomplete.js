/* Search Autocomplete — AJAX search with keyboard navigation */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        var input = document.getElementById('headerSearchInput');
        var dropdown = document.getElementById('searchAutocomplete');
        if (!input || !dropdown) return;

        var debounceTimer = null;
        var activeIndex = -1;

        function showDropdown(items) {
            if (!items || items.length === 0) {
                dropdown.classList.remove('show');
                dropdown.innerHTML = '';
                return;
            }

            dropdown.innerHTML = items.map(function (item, idx) {
                return '<a class="autocomplete-item" href="' + escapeHtml(item.url) + '" data-index="' + idx + '">' +
                    '<div class="item-title">' + escapeHtml(item.title) + '</div>' +
                    '<div class="item-path">' + escapeHtml(item.productName + ' / ' + item.versionNumber) + '</div>' +
                    '</a>';
            }).join('');
            dropdown.classList.add('show');
            activeIndex = -1;
        }

        function escapeHtml(str) {
            if (!str) return '';
            var div = document.createElement('div');
            div.appendChild(document.createTextNode(str));
            return div.innerHTML;
        }

        function highlightItem(index) {
            var items = dropdown.querySelectorAll('.autocomplete-item');
            items.forEach(function (el) { el.classList.remove('active'); });
            if (index >= 0 && index < items.length) {
                items[index].classList.add('active');
                items[index].scrollIntoView({ block: 'nearest' });
            }
            activeIndex = index;
        }

        input.addEventListener('input', function () {
            var query = input.value.trim();
            if (query.length < 2) {
                dropdown.classList.remove('show');
                return;
            }
            clearTimeout(debounceTimer);
            debounceTimer = setTimeout(function () {
                fetch('/api/search/autocomplete?q=' + encodeURIComponent(query))
                    .then(function (r) { return r.json(); })
                    .then(function (data) { showDropdown(data); })
                    .catch(function () { dropdown.classList.remove('show'); });
            }, 250);
        });

        input.addEventListener('keydown', function (e) {
            var items = dropdown.querySelectorAll('.autocomplete-item');
            if (!dropdown.classList.contains('show') || items.length === 0) return;

            if (e.key === 'ArrowDown') {
                e.preventDefault();
                highlightItem(Math.min(activeIndex + 1, items.length - 1));
            } else if (e.key === 'ArrowUp') {
                e.preventDefault();
                highlightItem(Math.max(activeIndex - 1, 0));
            } else if (e.key === 'Enter' && activeIndex >= 0) {
                e.preventDefault();
                items[activeIndex].click();
            } else if (e.key === 'Escape') {
                dropdown.classList.remove('show');
            }
        });

        // Close on outside click
        document.addEventListener('click', function (e) {
            if (!input.contains(e.target) && !dropdown.contains(e.target)) {
                dropdown.classList.remove('show');
            }
        });

        // Keyboard shortcut: Ctrl+K or / to focus search
        document.addEventListener('keydown', function (e) {
            if ((e.ctrlKey && e.key === 'k') || (e.key === '/' && e.target.tagName !== 'INPUT' && e.target.tagName !== 'TEXTAREA')) {
                e.preventDefault();
                input.focus();
                input.select();
            }
        });
    });
})();
