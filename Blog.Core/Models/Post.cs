using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Models
{
    public class Post
    {
        [Key]
        public int MyId { get; set; }  // PK
        [Required(ErrorMessage ="Title Is Required")]
        [StringLength(150),MinLength(3)]
        public string Title { get; set; }
        [Required(ErrorMessage = "Content Is Required")]
        [StringLength(500), MinLength(10)]
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        // Relations
        // user 
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }

        // category
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }


        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
