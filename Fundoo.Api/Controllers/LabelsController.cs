using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_ModelLayer.DTOs;
using Fundoo_ModelLayer.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static Azure.Core.HttpHeader;

namespace Fundoo.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LabelsController : ControllerBase
    {
        private readonly ILabelService labelBuss;
        public LabelsController(ILabelService labelBuss)
        {
            this.labelBuss = labelBuss;
        }

        [HttpPost("addLabel")]
        public IActionResult CreateLabel(Guid notesId, string labelName)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            Label label = labelBuss.CreateLabel(userId, labelName);

            if (label != null)
            {
                return Ok(new ResponseMdl<Label>
                {
                    IsSuccuss = true,
                    Data = label,
                    Message = "Label added successfully"
                });
            }

            return BadRequest(new ResponseMdl<Label>
            {
                IsSuccuss = false,
                Data = null,
                Message = "Adding label failed"
            });
        }

        [HttpGet("GetAllLabels")]
        public IActionResult FetchLabel()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            List<Label> labels = labelBuss.FetchLabel(userId);

            return Ok(new ResponseMdl<List<Label>>
            {
                IsSuccuss = true,
                Data = labels,
                Message = "Labels fetched successfully"
            });
        }

        [HttpDelete]
        [Authorize]
        [Route("DeleteLabel")]
        public IActionResult DeleteLabel(Guid LabelId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            bool label = labelBuss.DeleteLabel(userId, LabelId);

            if (label)
            {
                return Ok(new ResponseMdl<bool> { IsSuccuss = true, Data = label, Message = "label removed successfully " });
            }
            else
            {
                return BadRequest(new ResponseMdl<bool> { IsSuccuss = false, Data = label, Message = "Label removal has been failed " });
            }
        }


        [HttpPut]
        [Authorize]
        [Route("UpdateLabel")]
        public IActionResult UpdateLabel(Guid NotesId, string NewLabelname, Guid LabelId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            Label label = labelBuss.UpdateLabel(userId, LabelId, NewLabelname);

            if (label != null)
            {
                return Ok(new ResponseMdl<Label> { IsSuccuss = true, Data = label, Message = "label renamed successfully " });
            }
            else
            {
                return BadRequest(new ResponseMdl<Label> { IsSuccuss = false, Data = label, Message = "Label removal has been failed " });
            }
        }

        [HttpPost]
        [Authorize]
        [Route("AddLabelToNote")]
        public IActionResult AddLabelToNote(Guid LabelId, Guid NotesId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            bool label = labelBuss.AddLabelToNote(userId, LabelId, NotesId);

            if (label)
            {
                return Ok(new ResponseMdl<bool> { IsSuccuss = true, Data = label, Message = "label added to note successfully " });
            }
            else
            {
                return BadRequest(new ResponseMdl<bool> { IsSuccuss = false, Data = label, Message = "Label added has been failed " });
            }
        }

        [HttpDelete]
        [Authorize]
        [Route("RemoveLabel")]
        public IActionResult RemoveLabelFromNote(Guid LabelId, Guid NotesId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            bool label = labelBuss.RemoveLabelFromNote(userId, LabelId, NotesId);

            if (label)
            {
                return Ok(new ResponseMdl<bool> { IsSuccuss = true, Data = label, Message = "label added to note successfully " });
            }
            else
            {
                return BadRequest(new ResponseMdl<bool> { IsSuccuss = false, Data = label, Message = "Label added has been failed " });
            }
        }


        [Authorize]
        [HttpGet("GetNotesByLabel")]
        public IActionResult GetNotesByLabel(Guid labelId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            Guid userId = Guid.Parse(userIdClaim.Value);

            List<Note> label = labelBuss.GetNotesByLabel(userId, labelId);

            if (label != null)
            {
                return Ok(new ResponseMdl<List<Note>> { IsSuccuss = true, Data = label, Message = "Notes fetched successfully" });
            }
            else
            {
                return BadRequest(new ResponseMdl<List<Note>> { IsSuccuss = false, Data = label, Message = "Failed to fetch Notes" });
            }
        }
    }
}
