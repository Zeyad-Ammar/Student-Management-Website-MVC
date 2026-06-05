using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCD04.Models
{
    public class clsAdmin
    {
        [Key]
        [DisplayName("Admin ID")]
        public  int Id { get; set; }
        [DisplayName("Admin Name")]
        [Required(ErrorMessage = "The Name is Required")]
        [MaxLength(100, ErrorMessage = "The Name is Very Long")]
        [MinLength(3, ErrorMessage = "The Name is Very short")]

        public string Name { get; set; }
        [DisplayName("Admin Email")]
        [Required(ErrorMessage = "The Email is Required")]
        [DataType(DataType.EmailAddress)]
        [MaxLength(100, ErrorMessage = "The Email is Very Long")]
        [MinLength(3, ErrorMessage = "The Email is Very short")]
        public string Email { get; set; }

        [Required(ErrorMessage ="The Password is Required")]
        [MaxLength(45, ErrorMessage = "The Password is Very Long")]
        [MinLength(8, ErrorMessage = "The Password is Very short")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "The Confirm Password is Required")]
        [MaxLength(45, ErrorMessage = "The Confirm Password is Very Long")]
        [MinLength(8, ErrorMessage = "The Confirm Password is Very short")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password are not similar.")]

        public string ConfirmPassword { get; set; }





        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Email: {Email}";
        }

    }
}
