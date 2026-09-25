(function () {
    document.querySelectorAll('[data-portfolio-gallery]').forEach(function (gallery) {
        var slidesEl = gallery.querySelector('[data-portfolio-slides]');
        if (!slidesEl) return;

        var slides = slidesEl.querySelectorAll('.portfolio-detail__slide');
        if (slides.length <= 1) return;

        var thumbBtns = gallery.querySelectorAll('[data-portfolio-thumb]');
        var counter = gallery.querySelector('[data-portfolio-counter]');
        var prevBtn = gallery.querySelector('[data-portfolio-prev]');
        var nextBtn = gallery.querySelector('[data-portfolio-next]');
        var currentIndex = 0;
        var scrollRaf = 0;

        function updateUi() {
            thumbBtns.forEach(function (btn, index) {
                var isActive = index === currentIndex;
                btn.classList.toggle('is-active', isActive);
                btn.setAttribute('aria-current', isActive ? 'true' : 'false');
            });

            if (counter) {
                counter.textContent = (currentIndex + 1) + ' / ' + slides.length;
            }

            var activeThumb = thumbBtns[currentIndex];
            if (activeThumb) {
                activeThumb.scrollIntoView({
                    behavior: 'smooth',
                    inline: 'center',
                    block: 'nearest'
                });
            }
        }

        function goTo(index, smooth) {
            var nextIndex = Math.max(0, Math.min(index, slides.length - 1));
            if (nextIndex === currentIndex && smooth !== false) {
                return;
            }

            currentIndex = nextIndex;
            slidesEl.scrollTo({
                left: slides[currentIndex].offsetLeft,
                behavior: smooth === false ? 'auto' : 'smooth'
            });
            updateUi();
        }

        function getIndexFromScroll() {
            var scrollLeft = slidesEl.scrollLeft;
            var closestIndex = 0;
            var minDistance = Infinity;

            slides.forEach(function (slide, index) {
                var distance = Math.abs(slide.offsetLeft - scrollLeft);
                if (distance < minDistance) {
                    minDistance = distance;
                    closestIndex = index;
                }
            });

            return closestIndex;
        }

        slidesEl.addEventListener('scroll', function () {
            if (scrollRaf) return;

            scrollRaf = window.requestAnimationFrame(function () {
                scrollRaf = 0;
                var index = getIndexFromScroll();
                if (index !== currentIndex) {
                    currentIndex = index;
                    updateUi();
                }
            });
        }, { passive: true });

        thumbBtns.forEach(function (btn) {
            btn.addEventListener('click', function () {
                goTo(parseInt(btn.dataset.portfolioThumb, 10));
            });
        });

        if (prevBtn) {
            prevBtn.addEventListener('click', function () {
                goTo(currentIndex - 1);
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener('click', function () {
                goTo(currentIndex + 1);
            });
        }

        window.addEventListener('resize', function () {
            goTo(currentIndex, false);
        });

        updateUi();
    });
})();
