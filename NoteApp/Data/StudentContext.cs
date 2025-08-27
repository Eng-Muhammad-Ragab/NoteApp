using Microsoft.EntityFrameworkCore;
using NoteApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoteApp.Data
{
    public class StudentContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            var FileName = Path.Combine(path, "Students.db");
            optionsBuilder.UseSqlite("Filename="+FileName);
        }
        public DbSet<Student> Students{ get; set; }
        public DbSet<Note> Notes { get; set; }
    }
}
