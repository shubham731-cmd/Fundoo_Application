using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_DataAccessLayer.Interfaces;
using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;

namespace Fundoo_BusinessLogicLayer.Services
{
    public class CollaboratorService : ICollaboratorService
    {
        private readonly ICollaboratorRepository _repo;

        //  Inject REPOSITORY, not SERVICE
        public CollaboratorService(ICollaboratorRepository repo)
        {
            _repo = repo;
        }

        public Collaborator AddCollaborator(string email, Guid notesId, Guid userId)
        {
            return _repo.AddCollaborator(email, notesId, userId);
        }

        public List<Collaborator> GetCollaborator(Guid notesId, Guid userId)
        {
            return _repo.GetCollaborator(notesId, userId);
        }

        public bool RemoveCollaborator(string email, Guid notesId, Guid userId)
        {
            return _repo.RemoveCollaborator(email, notesId, userId);
        }

        public bool RemoveCollaboratorByID(Guid collabId, Guid userId)
        {
            return _repo.RemoveCollaboratorByID(collabId, userId);
        }
    }
}
