using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ЛР__2_TreeView.Models
{
    public class Class
    {
        public int Id { get; set; }
        public string Room { get; set; }

        [Column("subject_id")] // Указываем правильное имя столбца
        public int SubjectId { get; set; }

        public Subject Subject { get; set; }
    }
}
