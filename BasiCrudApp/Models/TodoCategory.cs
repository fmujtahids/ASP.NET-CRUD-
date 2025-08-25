using System.ComponentModel.DataAnnotations;

namespace BasiCrudApp.Models;

public class TodoCategory
{
    [Key]
    public int Id { get; set; }
    
    public string CategoryName { get; set; }
}