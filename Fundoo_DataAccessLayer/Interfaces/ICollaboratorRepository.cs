using Fundoo_ModelLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundoo_DataAccessLayer.Interfaces
{
    public interface ICollaboratorRepository
    {
        public Collaborator AddCollaborator(string email, Guid notesId, Guid userId);
        public List<Collaborator> GetCollaborator(Guid notesId, Guid userId);
        public bool RemoveCollaborator(string email, Guid notesId, Guid userId);
        public bool RemoveCollaboratorByID(Guid collabId, Guid userId);
    }
}
