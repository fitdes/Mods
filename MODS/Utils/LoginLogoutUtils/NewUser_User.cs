using System.ComponentModel.DataAnnotations;

namespace MODS.Utils.LoginLogoutUtils
{
    public class NewUser_User
    {
        //create class to hold user data --> values need to be assigned to db entity, but offers much greater flexibility over model binding
        [Required(ErrorMessage = "First Name Required!")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last Name Required!")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Username Required!")]
        public string Username { get; set; }
        public string Title { get; set; }
        [Required(ErrorMessage = "Email Required!")]
        public string Email { get; set; }
        [RegularExpression(@"^[+]?\d{5,13}$", ErrorMessage = "Please enter a valid phone number.")]
        public string Phone { get; set; } = "0";
        [Required(ErrorMessage = "Access Level Required!")]
        public string AccessLevel { get; set; }
    }
}