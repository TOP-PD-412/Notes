document.addEventListener("DOMContentLoaded", () => {
   document
   .querySelectorAll("[data-reorderable-container]")
   .forEach(container => {
       elements = container.querySelectorAll("[data-reorderable]");
       let dragged = null;
       let orderChanged = false;

       elements.forEach(element => {
           element.addEventListener("dragstart", (e) => { 
               if (e.target.closest("button, input, textarea, form, a")) {
                   e.preventDefault();
                   return;
               }

               dragged = element;
               orderChanged = false;
               e.dataTransfer.effectAllowed;
               e.dataTransfer.setData("note/pain", element.dataset.noteId);
               element.classList.add("dragging");
           });
           element.addEventListener("dragend", () => {
               
               element.classList.remove("dragging");
               if (dragged && orderChanged) void saveOrder(container);
               dragged = null;
               orderChanged = false;
           });
           element.addEventListener("dragover", (e) => { 

               e.preventDefault();
               if (!dragged) return;
               const target = e.target.closest("[data-reorderable]");
               if (!target || target === dragged) return;

               const targetRect = target.getBoundingClientRect();
               const targetCenter = (targetRect.left + targetRect.right) / 2;

               if (e.clientX > targetCenter)
                   target.after(dragged);
               else 
                   target.before(dragged);

               orderChanged = true;
           });
       });
   });
});

async function saveOrder(container) {
    const csrfToken = document.querySelector("input[name='__RequestVerificationToken']");
    const url = container.dataset.reorderUrl;
    if (!url || !csrfToken) return;
    const formData = new FormData();
    formData.append("__RequestVerificationToken", csrfToken.value);
    container.querySelectorAll("[data-reorderable]")
        .forEach((element, i) => {
            formData.append("ids", element.dataset.noteId);
        })

    const response = await fetch(url, {
        method: "POST",
        body: formData
    })

    if (!response.ok) 
        console.error("Не удалось поменять местами элементы");
    

} 