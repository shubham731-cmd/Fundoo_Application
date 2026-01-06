using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundoo_ModelLayer.DTOs
{
    public class UpdateNoteDto
    {
        public Guid NoteId { get; set; }   // Needed to identify note

        public string Title { get; set; }
        public string Content { get; set; }
        public string Color { get; set; }

        public bool IsPinned { get; set; }
        public bool IsArchived { get; set; }
    }
}
