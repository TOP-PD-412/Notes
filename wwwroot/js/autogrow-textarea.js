function setupAutogrowTextarea(textarea) {
    const resize = () => {
        textarea.style.height = "auto";
        textarea.style.height = `${textarea.scrollHeight}px`;
    };

    textarea.addEventListener("input", resize);
    resize();
}

document.addEventListener("DOMContentLoaded", () => {
    document
        .querySelectorAll('textarea[data-autogrow="true"]')
        .forEach(setupAutogrowTextarea);
});
