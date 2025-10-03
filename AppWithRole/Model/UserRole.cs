using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppWithRole.Model;
[Table("UserRole" , Schema = "dbo")]
public class UserRole
{
    [Key]
    public Guid UserId { get; set; }
    public string Username {get;set;} = string.Empty;
    public string Role {get;set;} = string.Empty;
    
}