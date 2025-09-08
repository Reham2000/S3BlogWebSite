using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Core.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Comment Content Is Required")]
        [MaxLength(100),MinLength(3)]
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relations
        // user
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
        // post
        [ForeignKey("Post")]
        public int PostId   { get; set; }
        public Post Post { get; set; }
    }
}
