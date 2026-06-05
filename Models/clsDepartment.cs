using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVCD04.Models
{
    public class clsDepartment
    {
        public int Id { get; set; }
        [DisplayName("Department Name")]
        [Required(ErrorMessage = "The Name is Required")]
        [MaxLength(100, ErrorMessage = "The Name is Very Long")]
        [MinLength(2, ErrorMessage = "The Name is Very short")]

        public string Name { get; set; }

        public virtual ICollection<clsStudent> Students { get; set; } = new HashSet<clsStudent>();


        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}";
        }
    }
}
