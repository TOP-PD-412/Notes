using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Notes.Models;
using Notes.Services;

namespace Notes.Pages
{

    public class IndexModel : PageModel
    {
        private readonly INoteService _notes;

        public List<Note> Notes = [];

        public IndexModel(INoteService notes) => _notes = notes;

        public void OnGet()
        {
            Notes = _notes.GetAll();
        }

        public IActionResult OnPostAdd(EditableNote editable)
        {
            if (editable == null || !ModelState.IsValid)
                return OnFail();

            _notes.Add(editable);
            return RedirectToPage();
        }

        public IActionResult OnPostUpdate(int id, EditableNote editable)
        {
            if (editable == null || !ModelState.IsValid)
                return OnFail();

            try
            {
                _notes.Update(id, editable);
                return RedirectToPage();
            }
            catch
            {
                return OnFail();
            }
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                _notes.Delete(id);
                return RedirectToPage(new { filter } );
            }
            catch
            {
                return OnFail();
            }
        }

        public IActionResult OnPostToggleImportance(int id)
        {
            try
            {
                _notes.ToggleImportance(id);
                return new OkResult();
            }
            catch
            {
                return BadRequest();
            }
        }

        public IActionResult OnPostReorder(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return BadRequest();

            try
            {
                _notes.Reorder(ids);
                return new OkResult();
            }
            catch
            {
                return BadRequest();
            }
        }

        private IActionResult OnFail()
        {
            Notes = _notes.GetAll(filter);
            return Page();
        }
    }
}
