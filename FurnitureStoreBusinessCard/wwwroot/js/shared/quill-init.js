(function () {
    var TOOLTIP_VIEWPORT_MARGIN = 8;

    function clampQuillTooltipToViewport(tooltip) {
        if (!tooltip || tooltip.classList.contains('ql-hidden')) return;

        var rect = tooltip.getBoundingClientRect();
        if (rect.width === 0 && rect.height === 0) return;

        var left = parseFloat(tooltip.style.left) || 0;

        if (rect.left < TOOLTIP_VIEWPORT_MARGIN) {
            tooltip.style.left = (left + (TOOLTIP_VIEWPORT_MARGIN - rect.left)) + 'px';
        } else if (rect.right > window.innerWidth - TOOLTIP_VIEWPORT_MARGIN) {
            tooltip.style.left = (left - (rect.right - (window.innerWidth - TOOLTIP_VIEWPORT_MARGIN))) + 'px';
        }
    }

    function watchQuillLinkTooltip(quillRoot) {
        var tooltip = quillRoot.querySelector('.ql-tooltip');
        if (!tooltip) return;

        var observer = new MutationObserver(function () {
            if (!tooltip.classList.contains('ql-hidden')) {
                requestAnimationFrame(function () {
                    clampQuillTooltipToViewport(tooltip);
                });
            }
        });

        observer.observe(tooltip, {
            attributes: true,
            attributeFilter: ['class', 'style']
        });
    }

    function initQuillEditors() {
        if (!window.Quill) return;

        document.querySelectorAll('[data-quill]').forEach(function (wrapper) {
            var textarea = wrapper.querySelector('textarea');
            if (!textarea) return;

            var editorEl = document.createElement('div');
            editorEl.className = 'quill-editor';
            wrapper.insertBefore(editorEl, textarea);
            textarea.style.display = 'none';

            var quill = new Quill(editorEl, {
                theme: 'snow',
                bounds: wrapper,
                modules: {
                    toolbar: [
                        [{ header: [1, 2, 3, false] }],
                        ['bold', 'italic', 'underline', 'strike'],
                        [{ list: 'ordered' }],
                        ['link'],
                        ['clean']
                    ]
                }
            });

            watchQuillLinkTooltip(editorEl);

            if (textarea.value) {
                quill.root.innerHTML = textarea.value;
            }

            var form = wrapper.closest('form');
            if (form) {
                form.addEventListener('submit', function () {
                    // Если только пустой параграф — считаем что описание не заполнено
                    var html = quill.root.innerHTML.trim();
                    if (html === '<p><br></p>' || html === '<p></p>' || html === '') {
                        textarea.value = '';
                    } else {
                        textarea.value = html;
                    }
                });
            }
        });
    }

    document.addEventListener('DOMContentLoaded', initQuillEditors);
})();