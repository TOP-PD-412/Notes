document.addEventListener("DOMContentLoaded", () => {
   document
    .querySelectorAll('input[data-image-preview="true"]')
    .forEach((input) => {
      const applyPreview = () => {
        const raw = (input.value ?? "").trim();
        if (!raw) {
          input.style.backgroundImage = "";
          return;
        }

        try {
          const url = new URL(raw);
          if (url.protocol !== "http:" && url.protocol !== "https:") {
            input.style.backgroundImage = "";
            return;
          }
          input.style.backgroundImage =
            `linear-gradient(rgba(255,255,255,0.65), rgba(255,255,255,0.65)), ` +
            `url("${url.toString()}")`;
        } catch {
          input.style.backgroundImage = "";
        }
      };

      input.addEventListener("input", applyPreview);
      input.addEventListener("change", applyPreview);
      applyPreview();
    });
});
