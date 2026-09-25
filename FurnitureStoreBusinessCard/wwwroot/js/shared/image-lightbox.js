(function () {
    var modal = document.getElementById('image-lightbox');
    if (!modal) return;

    var imageEl = modal.querySelector('.image-lightbox__image');
    var prevBtn = modal.querySelector('[data-lightbox-prev]');
    var nextBtn = modal.querySelector('[data-lightbox-next]');
    var counterEl = modal.querySelector('[data-lightbox-counter]');
    var closeTriggers = modal.querySelectorAll('[data-lightbox-close]');

    var groups = {};
    var currentGroup = [];
    var currentIndex = 0;

    function getImageSrc(el) {
        return el.dataset.lightboxSrc || el.currentSrc || el.src || '';
    }

    function collectGroups() {
        groups = {};

        document.querySelectorAll('[data-lightbox]').forEach(function (el) {
            var groupName = el.dataset.lightbox || 'default';
            if (!groups[groupName]) {
                groups[groupName] = [];
            }
            groups[groupName].push(el);
        });

        document.querySelectorAll('[data-lightbox-container]').forEach(function (container) {
            var groupName = container.dataset.lightboxContainer || 'default';
            if (!groups[groupName]) {
                groups[groupName] = [];
            }

            container.querySelectorAll('img').forEach(function (img) {
                if (!img.closest('[data-lightbox]')) {
                    groups[groupName].push(img);
                }
            });
        });
    }

    function updateView() {
        var item = currentGroup[currentIndex];
        if (!item) return;

        imageEl.src = getImageSrc(item);
        imageEl.alt = item.alt || 'Изображение';

        var hasMultiple = currentGroup.length > 1;
        prevBtn.hidden = !hasMultiple;
        nextBtn.hidden = !hasMultiple;

        if (hasMultiple) {
            counterEl.textContent = (currentIndex + 1) + ' / ' + currentGroup.length;
            counterEl.hidden = false;
        } else {
            counterEl.hidden = true;
        }
    }

    function openAt(groupName, index) {
        currentGroup = groups[groupName] || [];
        if (currentGroup.length === 0) return;

        currentIndex = Math.max(0, Math.min(index, currentGroup.length - 1));
        modal.hidden = false;
        document.body.style.overflow = 'hidden';
        updateView();
    }

    function close() {
        modal.hidden = true;
        document.body.style.overflow = '';
        imageEl.removeAttribute('src');
    }

    function showPrev() {
        if (currentGroup.length <= 1) return;
        currentIndex = (currentIndex - 1 + currentGroup.length) % currentGroup.length;
        updateView();
    }

    function showNext() {
        if (currentGroup.length <= 1) return;
        currentIndex = (currentIndex + 1) % currentGroup.length;
        updateView();
    }

    function onTriggerClick(event) {
        var trigger = event.currentTarget;
        var groupName = trigger.dataset.lightbox;

        if (!groupName && trigger.closest('[data-lightbox-container]')) {
            groupName = trigger.closest('[data-lightbox-container]').dataset.lightboxContainer;
        }

        if (!groupName) return;

        event.preventDefault();
        event.stopPropagation();

        var group = groups[groupName] || [];
        var index = group.indexOf(trigger);
        openAt(groupName, index >= 0 ? index : 0);
    }

    function bindTriggers() {
        document.querySelectorAll('[data-lightbox]').forEach(function (el) {
            el.addEventListener('click', onTriggerClick);
        });

        document.querySelectorAll('[data-lightbox-container] img').forEach(function (img) {
            if (img.closest('[data-lightbox]')) return;
            img.addEventListener('click', onTriggerClick);
        });
    }

    closeTriggers.forEach(function (trigger) {
        trigger.addEventListener('click', close);
    });

    prevBtn.addEventListener('click', function (event) {
        event.stopPropagation();
        showPrev();
    });

    nextBtn.addEventListener('click', function (event) {
        event.stopPropagation();
        showNext();
    });

    document.addEventListener('keydown', function (event) {
        if (modal.hidden) return;

        if (event.key === 'Escape') {
            close();
        } else if (event.key === 'ArrowLeft') {
            showPrev();
        } else if (event.key === 'ArrowRight') {
            showNext();
        }
    });

    var touchStartX = 0;
    var touchStartY = 0;

    modal.addEventListener('touchstart', function (event) {
        if (modal.hidden || event.touches.length !== 1) return;
        touchStartX = event.touches[0].clientX;
        touchStartY = event.touches[0].clientY;
    }, { passive: true });

    modal.addEventListener('touchend', function (event) {
        if (modal.hidden || event.changedTouches.length !== 1) return;

        var deltaX = event.changedTouches[0].clientX - touchStartX;
        var deltaY = event.changedTouches[0].clientY - touchStartY;

        if (Math.abs(deltaX) < 48 || Math.abs(deltaX) < Math.abs(deltaY)) return;

        if (deltaX > 0) {
            showPrev();
        } else {
            showNext();
        }
    }, { passive: true });

    document.addEventListener('DOMContentLoaded', function () {
        collectGroups();
        bindTriggers();
    });
})();
