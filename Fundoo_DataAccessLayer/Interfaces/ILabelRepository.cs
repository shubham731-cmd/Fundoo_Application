using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Azure.Core.HttpHeader;

namespace Fundoo_DataAccessLayer.Interfaces
{
    public interface ILabelRepository
    {
        //Label Create(Label label);
        //IEnumerable<Label> GetAll(Guid userId);
        //bool AssignLabel(Guid noteId, Guid labelId, Guid userId);
        //bool RemoveLabel(Guid noteId, Guid labelId, Guid userId);
        //bool Delete(Guid labelId, Guid userId);
        Label CreateLabel(Guid userId, string labelName);
        public List<Label> FetchLabel(Guid userId);
        public bool DeleteLabel(Guid userId, Guid labelId);
        public Label UpdateLabel(Guid userId, Guid labelId, string newLabelname);
        public bool AddLabelToNote(Guid userId, Guid labelId, Guid notesid);

        public bool RemoveLabelFromNote(Guid userId, Guid labelId, Guid notesid);
        public List<Note> GetNotesByLabel(Guid userId, Guid labelId);

    }

}
