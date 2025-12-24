using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ЛР__2_TreeView.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [Column("teacher_id")] // Указываем правильное имя столбца
        public int TeacherId { get; set; }

        public Teacher Teacher { get; set; }
        public List<Class> Classes { get; set; } = new List<Class>();
    }
}
