using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Azure.Core.HttpHeader;

namespace Fundoo_BusinessLogicLayer.Interfaces
{
    public interface ILabelService
    {
        //Label Create(string name, Guid userId);

        //IEnumerable<Label> GetAll(Guid userId);
        //bool Assign(int noteId, int labelId, int userId);
        //bool Remove(Guid noteId, Guid labelId, Guid userId);

        //bool Delete(Guid labelId, Guid userId);
        public Label CreateLabel(Guid userId, string labelName);

        public List<Label> FetchLabel(Guid userId);
        public bool DeleteLabel(Guid userId, Guid labelid);
        public Label UpdateLabel(Guid userId, Guid labelId, string newLabelname);
        public bool AddLabelToNote(Guid userId, Guid labelId, Guid Notesid);
        public bool RemoveLabelFromNote(Guid userId, Guid labelId, Guid notesId);
        public List<Note> GetNotesByLabel(Guid userId, Guid labelId);


    }
}
