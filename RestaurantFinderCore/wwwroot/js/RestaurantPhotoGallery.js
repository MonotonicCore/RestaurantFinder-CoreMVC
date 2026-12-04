const photoCarousel = document.querySelector('.photo-carousel-body');

if (photoCarousel) {
    const track = photoCarousel.querySelector('.photo-carousel-track');
    const previous = photoCarousel.querySelector('.photo-carousel-prev');
    const next = photoCarousel.querySelector('.photo-carousel-next');

    let moving = false;

    async function movePhoto(direction) {
        if (moving || track.children.length < 2) {
            return;
        }

        moving = true;

        const gap = parseFloat(getComputedStyle(track).columnGap) || 0;
        const distance = track.firstElementChild.getBoundingClientRect().width + gap;

        const duration = window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 0: 350;

        if (direction === -1) {
            track.prepend(track.lastElementChild);
        }

        const animation = track.animate(
            direction === 1
                ? [
                    { transform: 'translateX(0)' },
                    { transform: `translateX(-${distance}px)` }
                ]
                : [
                    { transform: `translateX(-${distance}px)` },
                    { transform: 'translateX(0)' }
                ],
            {
                duration: duration,
                easing: 'ease-in-out'
            }
        );

        try {
            await animation.finished;

            if (direction === 1) {
                track.append(track.firstElementChild);
            }
        }
        finally {
            animation.cancel();
            moving = false;
        }
    }

    previous?.addEventListener('click', () => movePhoto(-1));
    next?.addEventListener('click', () => movePhoto(1));
}