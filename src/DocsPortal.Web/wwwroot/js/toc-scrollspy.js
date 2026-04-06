/* TOC Scroll Spy — Highlight active heading in the right TOC */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        var tocLinks = document.querySelectorAll('.toc-list a');
        if (tocLinks.length === 0) return;

        var headings = [];
        tocLinks.forEach(function (link) {
            var id = link.getAttribute('href');
            if (id && id.startsWith('#')) {
                var el = document.getElementById(id.substring(1));
                if (el) headings.push({ el: el, link: link });
            }
        });

        if (headings.length === 0) return;

        var headerOffset = parseInt(getComputedStyle(document.documentElement).getPropertyValue('--dp-header-height')) || 56;
        var scrollOffset = headerOffset + 20;

        function onScroll() {
            var scrollY = window.scrollY + scrollOffset;
            var current = null;

            for (var i = headings.length - 1; i >= 0; i--) {
                if (headings[i].el.offsetTop <= scrollY) {
                    current = headings[i];
                    break;
                }
            }

            tocLinks.forEach(function (link) { link.classList.remove('active'); });
            if (current) {
                current.link.classList.add('active');
            }
        }

        var ticking = false;
        window.addEventListener('scroll', function () {
            if (!ticking) {
                requestAnimationFrame(function () {
                    onScroll();
                    ticking = false;
                });
                ticking = true;
            }
        });

        // Initial highlight
        onScroll();
    });
})();
