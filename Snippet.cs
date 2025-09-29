using System;
using System.ComponentModel.DataAnnotations;

namespace CodeSnippetLibrary.Models
{
    public class Snippet
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Title { get; set; }
        
        [StringLength(500)]
        public string Description { get; set; }
        
        [Required]
        public string Code { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Language { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        
        [StringLength(50)]
        public string Author { get; set; }
        
        public bool IsPublic { get; set; } = true;
    }
}