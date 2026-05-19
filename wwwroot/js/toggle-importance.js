document.addEventListener("DOMContentLoaded", () => {
    const csrfToken = document.querySelector("input[name='__RequestVerificationToken']");

   document
   .querySelectorAll("[data-importance-root]")
   .forEach(container => {
       const view = container.querySelector("[data-toggle-importance-url]");
       const url = view.dataset.toggleImportanceUrl;
       if (!url) return;

       container.addEventListener("dblclick", async (e) => {
           if (e.target.closest("button, input, textarea, form, a")) return;

           const formData = new FormData();
           formData.append("__RequestVerificationToken", csrfToken.value);

           try {
               const response = await fetch(url, {
                   method: "POST",
                   body: formData
               });
               if (!response.ok) throw new Error("Toggle Importance failed");
               container.classList.toggle("note-important")
           } catch (err) {
               console.error(err);
           }
       })
   })
});
