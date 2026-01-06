using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fundoo_ModelLayer.Entity
{
    public class NoteLabel
    {
        public Guid NoteId { get; set; }
        public Note Note { get; set; }

        public Guid LabelId { get; set; }
        public Label Label { get; set; }
    }
}
