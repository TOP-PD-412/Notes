using Notes.Models;

namespace Notes.Services
{
    public class InMemoryNoteService : INoteService
    {
        private static int _idCounter = 0;

        private static readonly List<Note> _notes = [];

        public InMemoryNoteService()
        {
            Add(new EditableNote
            {
                Title = "Fisrt Note",
                Description = "The best description",
                ImageUrl = "https://png.pngtree.com/thumb_back/fh260/background/20240913/pngtree-cosmos-flowers-beautiful-garden-hd-background-wallpaper-desktop-image_16179045.jpg"
            });
            Add(new EditableNote
            {
                Title = "Second Note",
                ImageUrl = "https://img.freepik.com/free-vector/tropical-leaves-background_52683-37826.jpg?semt=ais_hybrid&w=740&q=80"
            });
        }

        public void Add(EditableNote editable)
        {
            var sortingOrder = _notes.Count != 0 ? _notes.Max(note => note.SortingOrder) + 1 : 0;
            _notes.Add(new Note(editable)
            {
                Id = _idCounter++,
                SortingOrder = sortingOrder
            });
        }

        public List<Note> GetAll() => [.. _notes.OrderBy(note => note.SortingOrder)];

        public void Update(int id, EditableNote editable)
        {
            var note = _notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            note.Update(editable);
        }

        public void Delete(int id)
        {
            var idx = _notes.FindIndex(note => note.Id == id);
            if (idx == -1) throw new IndexOutOfRangeException();
            _notes.RemoveAt(idx);
        }

        public void ToggleImportance(int id)
        {
            var note = _notes.FirstOrDefault(note => note.Id == id) ?? throw new IndexOutOfRangeException();
            note.ToggleImportance();
        }

        public void Reorder(List<int> ids)
        {
            var reording = _notes.ToDictionary(note => note.Id);
            for (var order = 0; order < ids.Count; order++)
                reording[ids[order]].SortingOrder = order;
        }
    }
}
