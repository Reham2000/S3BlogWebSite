using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Models
{
    public class User
    {
        //public Guid Id { get; set; }
        [Key]
        public int Id { get; set; }  // PK
        [Required(ErrorMessage = "UserName Is Required")] // 1 : max char
        [StringLength(150),MinLength(4)]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Email Is Required")]
        //[RegularExpression(pattern)]
        [EmailAddress(ErrorMessage ="Email InValid")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }



        // Relations
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
