using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;

namespace Fundoo_BusinessLogicLayer.Services
{
    public class LabelService : ILabelService
    {
        private readonly ILabelRepository labelRepo;

        public LabelService(ILabelRepository repo)
        {
            labelRepo = repo;
        }

        public Label CreateLabel(Guid UserId, string labelName)
        {
            return labelRepo.CreateLabel(UserId, labelName);
        }

        public List<Label> FetchLabel(Guid userId)
        {
            return labelRepo.FetchLabel(userId);
        }

        public bool DeleteLabel( Guid userId, Guid labelId)
        {
            return labelRepo.DeleteLabel( userId, labelId);
        }

        public Label UpdateLabel(Guid userId, Guid labelId, string newLabelname)
        {
            return labelRepo.UpdateLabel( userId, labelId, newLabelname);
        }

        public bool AddLabelToNote(Guid userId, Guid labelId, Guid Notesid)
        {
            return labelRepo.AddLabelToNote(userId,labelId,Notesid);
        }

        public bool RemoveLabelFromNote(Guid userId, Guid labelId, Guid notesId)
        {
            return labelRepo.RemoveLabelFromNote( userId, labelId, notesId);
        }

        public List<Note> GetNotesByLabel(Guid userId, Guid labelId)
        {
            return labelRepo.GetNotesByLabel(userId,labelId);
        }

    }
}
