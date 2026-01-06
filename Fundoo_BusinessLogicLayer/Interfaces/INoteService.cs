using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundoo_BusinessLogicLayer.Interfaces
{
    public interface INoteService
    {
        Note Create(Note note);
        IEnumerable<Note> GetAll(Guid userId);
        Note Update(Note note);
        bool Delete(Guid noteId, Guid userId);
        bool PermanentDelete(Guid noteId, Guid userId);

    }
}
