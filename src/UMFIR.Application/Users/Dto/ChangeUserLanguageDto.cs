using System.ComponentModel.DataAnnotations;

namespace UMFIR.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}