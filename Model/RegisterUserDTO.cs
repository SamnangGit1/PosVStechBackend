namespace Eletronic_Api.Model
{
    public class RegisterUserDTO
    {
        public int? StaffID { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public bool IsAdmin { get; set; } = false;
        public IFormFile? ProfileFile { get; set; }
    }
}
