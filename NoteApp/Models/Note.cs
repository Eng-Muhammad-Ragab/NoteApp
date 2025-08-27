using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoteApp.Models
{
    public class Note
    {
        [Key]
        public int NoteId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }


    }
}
