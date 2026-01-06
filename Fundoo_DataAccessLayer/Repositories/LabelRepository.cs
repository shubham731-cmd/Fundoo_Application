using Fundoo_DataAccessLayer.Fundoo_DBContext;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Azure.Core.HttpHeader;

namespace Fundoo_DataAccessLayer.Repositories
{
    public class LabelRepository : ILabelRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public LabelRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        public Label CreateLabel(Guid userId, string labelName)
        {
            if (string.IsNullOrWhiteSpace(labelName))
                throw new Exception("Label name cannot be empty");

            bool exists = _dbContext.Labels
                .Any(l => l.UserId == userId && l.LabelName == labelName);

            if (exists)
                throw new Exception("Label already exists");

            var label = new Label
            {
                LabelName = labelName,
                UserId = userId,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _dbContext.Labels.Add(label);
            _dbContext.SaveChanges();

            return label;
        }

        public List<Label> FetchLabel(Guid userId)
        {
            return _dbContext.Labels.Where(l => l.UserId == userId).OrderBy(l => l.LabelName).ToList();
        }

        public bool GetNotesByID(Guid notesId, Guid userId)
        {
            return _dbContext.Notes.Any(n => n.NoteId == notesId && n.UserId == userId);
        }

        public Label UpdateLabel(Guid userId, Guid labelId, string newLabelName)
        {
            if (string.IsNullOrWhiteSpace(newLabelName))
                throw new Exception("Label name cannot be empty");

            var label = _dbContext.Labels
                .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

            if (label == null)
                throw new Exception("Label not found");

            bool duplicate = _dbContext.Labels.Any(l =>
                l.UserId == userId &&
                l.LabelId != labelId &&
                l.LabelName == newLabelName);

            if (duplicate)
                throw new Exception("Label name already exists");

            label.LabelName = newLabelName;
            label.UpdatedAt = DateTime.Now;

            _dbContext.SaveChanges();
            return label;
        }

        public bool DeleteLabel(Guid userId, Guid labelId)
        {
            var label = _dbContext.Labels
                .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

            if (label == null)
                throw new Exception("Label not found");

            var mappings = _dbContext.NoteLabels
                .Where(nl => nl.LabelId == labelId)
                .ToList();

            _dbContext.NoteLabels.RemoveRange(mappings);
            _dbContext.Labels.Remove(label);

            _dbContext.SaveChanges();
            return true;
        }


        public bool AddLabelToNote(Guid userId, Guid labelId, Guid noteId)
        {
            var note = _dbContext.Notes
                .FirstOrDefault(n => n.NoteId == noteId && n.UserId == userId);

            if (note == null)
                throw new Exception("Note not found");

            var label = _dbContext.Labels
                .FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

            if (label == null)
                throw new Exception("Label not found");

            bool exists = _dbContext.NoteLabels.Any(nl =>
                nl.NoteId == noteId && nl.LabelId == labelId);

            if (exists)
                throw new Exception("Label already added to this note");

            var noteLabel = new NoteLabel
            {
                NoteId = noteId,
                LabelId = labelId
            };

            _dbContext.NoteLabels.Add(noteLabel);
            _dbContext.SaveChanges();

            return true;
        }

        public bool RemoveLabelFromNote(Guid userId, Guid labelId, Guid noteId)
        {
            var note = _dbContext.Notes
                .FirstOrDefault(n => n.NoteId == noteId && n.UserId == userId);

            if (note == null)
                throw new Exception("Note not found");

            var noteLabel = _dbContext.NoteLabels
                .FirstOrDefault(nl => nl.NoteId == noteId && nl.LabelId == labelId);

            if (noteLabel == null)
                throw new Exception("Label not associated with this note");

            _dbContext.NoteLabels.Remove(noteLabel);
            _dbContext.SaveChanges();

            return true;
        }

        public List<Note> GetNotesByLabel(Guid userId, Guid labelId)
        {
            var label = _dbContext.Labels.FirstOrDefault(l => l.LabelId == labelId && l.UserId == userId);

            if (label == null)
                throw new Exception("Label not found");

            return _dbContext.NoteLabels.Where(nl => nl.LabelId == labelId).Select(nl => nl.Note).Where(n => n.UserId == userId).ToList();
        }
    }

}
