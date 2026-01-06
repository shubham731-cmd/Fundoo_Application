using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fundoo_ModelLayer.Entity;

namespace Fundoo_DataAccessLayer.Interfaces
{
    public interface INoteRepository
    {
        Note CreateNote(Note note);
        IEnumerable<Note> GetAllNotes(Guid userId);
        Note UpdateNote(Note note);
        bool DeleteNote(Guid noteId, Guid userId);
        bool PermanentDelete(Guid noteId, Guid userId);

    }
}
