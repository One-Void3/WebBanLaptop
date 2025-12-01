function scrollList(elementId, scrollAmount) {
    const container = document.getElementById(elementId);
    if (container) {
        container.scrollBy({ left: scrollAmount, behavior: 'smooth' });
    }
}
