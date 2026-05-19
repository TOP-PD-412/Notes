using Notes.Models;

namespace Notes.Services
{
    public interface INoteService
    {
        public List<Note> GetAll(ImportanceFilter filter);
        public void Add(EditableNote editable);
        public void Update(int id, EditableNote editable);
        public void Delete(int id);
        public void ToggleImportance(int id);
        public void Reorder(List<int> ids);
    }
}
