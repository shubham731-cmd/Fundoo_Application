using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Entity;
using Fundoo_DataAccessLayer.Fundoo_DBContext;

namespace Fundoo_DataAccessLayer.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly ApplicationDbContext _context;

        public NoteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Note CreateNote(Note note)
        {
            _context.Notes.Add(note);
            _context.SaveChanges();
            return note;
        }

        //  Guid instead of int
        public IEnumerable<Note> GetAllNotes(Guid userId)
        {
            return _context.Notes
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .ToList();
        }

        public Note UpdateNote(Note note)
        {
            var existing = _context.Notes
                .FirstOrDefault(n => n.NoteId == note.NoteId && n.UserId == note.UserId);

            if (existing == null)
                return null;

            existing.Title = note.Title;
            existing.Content = note.Content;
            existing.Color = note.Color;
            existing.IsPinned = note.IsPinned;
            existing.IsArchived = note.IsArchived;
            existing.UpdatedAt = DateTime.UtcNow;

            _context.SaveChanges();
            return existing;
        }

        //  Guid instead of int
        public bool DeleteNote(Guid noteId, Guid userId)
        {
            var note = _context.Notes
                .FirstOrDefault(n => n.NoteId == noteId && n.UserId == userId);

            if (note == null)
                return false;

            note.IsDeleted = true;
            _context.SaveChanges();
            return true;
        }
        public bool PermanentDelete(Guid noteId, Guid userId)
        {
            var note = _context.Notes
                .FirstOrDefault(n => n.NoteId == noteId && n.UserId == userId);

            if (note == null)
                return false;

            _context.Notes.Remove(note); //  HARD DELETE
            _context.SaveChanges();

            return true;
        }

    }
}
