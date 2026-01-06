using Fundoo_DataAccessLayer.Fundoo_DBContext;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundoo_DataAccessLayer.Repositories
{
    public class CollaboratorRepository:ICollaboratorRepository
    {
        private readonly ApplicationDbContext dBContext;
        public CollaboratorRepository(ApplicationDbContext fundooDBContext)
        {
            this.dBContext = fundooDBContext;
        }
        public Collaborator AddCollaborator(string email, Guid notesId, Guid userId)
        {
            email = email.ToLower();

            // 1. Check note ownership
            var note = dBContext.Notes
                .FirstOrDefault(n => n.NoteId == notesId && n.UserId == userId);

            if (note == null)
                throw new Exception("Note not found");

            // 2. Prevent duplicate collaborator
            bool exists = dBContext.Collaborators.Any(c =>
                c.Email == email &&
                c.NoteId == notesId &&
                c.UserId == userId);

            if (exists)
                throw new Exception("Collaborator already exists");

            // 3. Add collaborator
            var collaborator = new Collaborator
            {
                Email = email,
                NoteId = notesId,
                UserId = userId,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            dBContext.Collaborators.Add(collaborator);
            dBContext.SaveChanges();

            return collaborator;
        }


        public List<Collaborator> GetCollaborator(Guid notesId, Guid userId)
        {
            bool noteExists = dBContext.Notes
                .Any(n => n.NoteId == notesId && n.UserId == userId);

            if (!noteExists)
                throw new Exception("Note not found");

            return dBContext.Collaborators
                .Where(c => c.NoteId == notesId && c.UserId == userId)
                .ToList();
        }

        public bool RemoveCollaborator(string email, Guid notesId, Guid userId)
        {
            email = email.ToLower();

            var collaborator = dBContext.Collaborators
                .FirstOrDefault(c =>
                    c.Email == email &&
                    c.NoteId == notesId &&
                    c.UserId == userId);

            if (collaborator == null)
                throw new Exception("Collaborator not found");

            dBContext.Collaborators.Remove(collaborator);
            dBContext.SaveChanges();
            return true;
        }

        public bool RemoveCollaboratorByID(Guid collabId, Guid userId)
        {
            var collaborator = dBContext.Collaborators
                .FirstOrDefault(c => c.CollaboratorId == collabId && c.UserId == userId);

            if (collaborator == null)
                throw new Exception("Collaborator not found");

            dBContext.Collaborators.Remove(collaborator);
            dBContext.SaveChanges();
            return true;
        }
    }
}
