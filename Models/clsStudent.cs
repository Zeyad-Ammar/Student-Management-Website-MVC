using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCD04.Models
{
    public class clsStudent
    {
        [DisplayName("Student ID")]
        
        public int Id { get; set; }
        [DisplayName("Student Name")]
        [Required(ErrorMessage ="The Name is Required")]
        [MaxLength(100,ErrorMessage ="The Name is Very Long")]
        [MinLength(3, ErrorMessage = "The Name is Very short")]

        public string Name { get; set; }
        [DisplayName("Student Age")]
        [Required(ErrorMessage = "The Age is Required")]
        [Range(18,25, ErrorMessage = "The Age must between 18 and 25")]
        public int Age { get; set; }
        [DisplayName("Student Address")]
        [Required(ErrorMessage = "The Address is Required")]
        [StringLength(100,ErrorMessage ="The Address is very Long")]
        public string Address { get; set; }
        [DisplayName("Student Email")]
        [Required(ErrorMessage = "The Email is Required")]
        [DataType(DataType.EmailAddress)]
        [MaxLength(100, ErrorMessage = "The Email is Very Long")]
        [MinLength(3, ErrorMessage = "The Email is Very short")]
        public string Email {  get; set; }
        [DisplayName("Student Phone")]
        [Required(ErrorMessage = "The Phone is Required")]
        [MaxLength(15, ErrorMessage = "The Phone is Very Long")]
        [MinLength(11, ErrorMessage = "The Phone is Very short")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "The Password is Required")]
        [MaxLength(45, ErrorMessage = "The Password is Very Long")]
        [MinLength(8, ErrorMessage = "The Password is Very short")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [NotMapped]
        [Required(ErrorMessage = "The Confirm Password is Required")]
        [MaxLength(45, ErrorMessage = "The Password is Very Long")]
        [MinLength(8, ErrorMessage = "The Password is Very short")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password are not similar.")]
        public string ConfirmPassword { get; set; }
        [DisplayName("Student DepartmentID")]
        [Required]
        public int DepartmentId { get; set; }


        public virtual clsDepartment Department { get; set; }


        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Age: {Age}, Address: {Address}, Email: {Email}, Phone: {Phone}, DeptId: {DepartmentId}";
        }



    }
}
