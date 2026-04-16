using System.ComponentModel.DataAnnotations;

namespace WebAppPustok.ViewModels
{
    public class UserLoginVm
    {
        [Required]
        public string UserNameOrEmail { get; set; }
        [Required]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
