/* Sidebar Navigation — Mobile toggle, collapse/expand sections */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        var sidebar = document.querySelector('.docs-sidebar');
        var overlay = document.querySelector('.sidebar-overlay');
        var toggle = document.querySelector('.sidebar-toggle');

        // Mobile toggle
        if (toggle && sidebar && overlay) {
            toggle.addEventListener('click', function () {
                sidebar.classList.toggle('show');
                overlay.classList.toggle('show');
            });
            overlay.addEventListener('click', function () {
                sidebar.classList.remove('show');
                overlay.classList.remove('show');
            });
        }

        // Collapsible sections
        var sectionTitles = document.querySelectorAll('.sidebar-nav .nav-section-title');
        sectionTitles.forEach(function (title) {
            title.addEventListener('click', function () {
                var children = title.nextElementSibling;
                if (!children) return;
                title.classList.toggle('collapsed');
                if (children.classList.contains('collapsed')) {
                    children.classList.remove('collapsed');
                    children.style.maxHeight = children.scrollHeight + 'px';
                } else {
                    children.style.maxHeight = children.scrollHeight + 'px';
                    // Force reflow
                    children.offsetHeight;
                    children.classList.add('collapsed');
                    children.style.maxHeight = '0';
                }
            });
        });

        // Initialize: expand sections with active link
        var activeLink = document.querySelector('.sidebar-nav .nav-link.active');
        if (activeLink) {
            var section = activeLink.closest('.nav-section');
            if (section) {
                var title = section.querySelector('.nav-section-title');
                var children = section.querySelector('.nav-children');
                if (title && children) {
                    title.classList.remove('collapsed');
                    children.classList.remove('collapsed');
                    children.style.maxHeight = children.scrollHeight + 'px';
                }
            }
            // Scroll active link into view
            activeLink.scrollIntoView({ block: 'center', behavior: 'auto' });
        }
    });
})();
