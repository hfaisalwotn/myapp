/* Copy Code — Adds copy button to all <pre> code blocks */
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        var blocks = document.querySelectorAll('.article-content pre');
        blocks.forEach(function (pre) {
            var btn = document.createElement('button');
            btn.className = 'code-copy-btn';
            btn.type = 'button';
            btn.textContent = 'Copy';
            btn.setAttribute('aria-label', 'Copy code to clipboard');

            btn.addEventListener('click', function () {
                var code = pre.querySelector('code');
                var text = code ? code.textContent : pre.textContent;
                navigator.clipboard.writeText(text).then(function () {
                    btn.textContent = 'Copied!';
                    btn.classList.add('copied');
                    setTimeout(function () {
                        btn.textContent = 'Copy';
                        btn.classList.remove('copied');
                    }, 2000);
                });
            });

            pre.style.position = 'relative';
            pre.appendChild(btn);
        });
    });
})();
