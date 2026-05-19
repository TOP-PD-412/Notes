using Notes.Data;
using Notes.Data.Entities;
using Notes.Models;

enum ImportanceFilter {
    All, 
    ImportantOnly, 
    NotImportantOnly
}

namespace Notes.Services
{
    public class SqliteNoteService : INoteService
    {
        private readonly AppDbContext _context;

        public SqliteNoteService(AppDbContext context)
        {
            _context = context;
        }

        public void Add(EditableNote editable)
        {
            var sortingOrder = _context.Notes.Any() ? _context.Notes.Max(note => note.SortingOrder) + 1 : 0;
            _context.Notes.Add(new NoteEntity(editable)
            {
                SortingOrder = sortingOrder
            });
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.Notes.FirstOrDefault(entity => entity.Id == id) ?? throw new IndexOutOfRangeException();
            _context.Notes.Remove(entity);
            _context.SaveChanges();
        }

        public List<Note> GetAll(ImportanceFilter filter)
        {
            var query = _context.Notes.AsQueryable();
            switch (filter) 
            {
                case ImportanceFilter.ImportantOnly:
                    break;
                case ImportanceFilter.NotImportantOnly:
                    break;
            }

            return [.. query.OrderBy(entity => entity.CreatedAt)
                .Select(entity => entity.ToNote())
                ];
        }

        public void Reorder(List<int> ids)
        {
            var reording = _context.Notes.ToDictionary(note => note.Id);
            for (var order = 0; order < ids.Count; order++)
                reording[ids[order]].SortingOrder = order;
            _context.SaveChanges();
        }

        public void ToggleImportance(int id)
        {
            var entity = _context.Notes.FirstOrDefault(entity => entity.Id == id) ?? throw new IndexOutOfRangeException();
            entity.ToggleImportance();
            _context.SaveChanges();
        }

        public void Update(int id, EditableNote editable)
        {
            var entity = _context.Notes.FirstOrDefault(entity => entity.Id == id) ?? throw new IndexOutOfRangeException();
            entity.Update(editable);
            _context.SaveChanges();
        }
    }
}
