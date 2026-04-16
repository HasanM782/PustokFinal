using System.ComponentModel.DataAnnotations;

namespace WebAppPustok.Areas.Manage.ViewModels
{
    public class AdminLoginVm
    {
        [Required]
        public string Username { get; set; } 
        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
