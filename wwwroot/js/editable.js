document.addEventListener("DOMContentLoaded", () => {
  const containers = document.querySelectorAll("[data-editable]");
  containers.forEach(container => {
      const view = container.querySelector("[data-view]");
      const editor = container.querySelector("[data-editor]");
      const editButton = container.querySelector("[data-control-edit]");
      const abortButton = container.querySelector("[data-control-abort]");

      editButton.addEventListener("click", () => {
          view.hidden = true;
          editor.hidden = false;
      });

      abortButton.addEventListener("click", () => {
          view.hidden = false;
          editor.hidden = true;
      })
  })
});
