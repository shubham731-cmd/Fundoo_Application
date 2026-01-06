using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_ModelLayer.DTOs;
using Fundoo_ModelLayer.Entity;
using Fundoo_ModelLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Fundoo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollabaratorController : ControllerBase
    {
        private readonly ICollaboratorService _collab;



        public CollabaratorController(ICollaboratorService collab)
        {
            _collab = collab;
        }

        [Authorize]
        [HttpPost]
        [Route("AddCollaborator")]
        public IActionResult AddCollaborator(string Email, Guid notesId)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            Collaborator collaborator = _collab.AddCollaborator(Email, notesId, userId);

            if (collaborator != null)
            {
                return Ok(new ResponseMdl<Collaborator> { Data = collaborator, IsSuccuss = true, Message = "Collaborator Added" });
            }
            else
            {
                return BadRequest(new ResponseMdl<Collaborator> { Data = collaborator, IsSuccuss = false, Message = "Unable to Add Collaborator" });
            }
        }

        [Authorize]
        [HttpGet]
        [Route("GetCollaborator")]
        public IActionResult GetCollaborator(Guid notesId)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            List<Collaborator> collaborators = _collab.GetCollaborator(notesId, userId);

            if (collaborators != null)
            {
                return Ok(new ResponseMdl<List<Collaborator>> { Data = collaborators, IsSuccuss = true, Message = "Collaborator Fetched" });
            }
            else
            {
                return BadRequest(new ResponseMdl<List<Collaborator>> { Data = collaborators, IsSuccuss = false, Message = "Unable to Add Collaborator" });
            }
        }


        [Authorize]
        [HttpDelete]
        [Route("RemoveCollaboratorByEmail")]
        public IActionResult RemoveCollaborator(string Email, Guid notesId)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            bool collaborator = _collab.RemoveCollaborator(Email, notesId, userId);

            if (collaborator)
            {
                return Ok(new ResponseMdl<bool> { Data = collaborator, IsSuccuss = true, Message = "Collaborator has been Removed " });
            }
            else
            {
                return BadRequest(new ResponseMdl<bool> { Data = collaborator, IsSuccuss = false, Message = "Unable to remove Collaborator" });
            }
        }

        [Authorize]
        [HttpDelete]
        [Route("RemoveCollaborator")]
        public IActionResult RemoveCollaborator(Guid CollabId)
        {

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            bool collaborator = _collab.RemoveCollaboratorByID(CollabId, userId);

            if (collaborator)
            {
                return Ok(new ResponseMdl<bool> { Data = collaborator, IsSuccuss = true, Message = "Collaborator has been Removed " });
            }
            else
            {
                return BadRequest(new ResponseMdl<bool> { Data = collaborator, IsSuccuss = false, Message = "Unable to remove Collaborator" });
            }
        }

    }
}
