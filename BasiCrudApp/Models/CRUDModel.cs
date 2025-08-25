using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BasiCrudApp.Models;

public class CRUDModel
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    [Required]
    public string Description { get; set; }
    
    [Required]
    public string Category { get; set; }
}