using System.ComponentModel.DataAnnotations;

namespace UMFIR.Configuration.Dto
{
    public class ChangeUiThemeInput
    {
        [Required]
        [StringLength(32)]
        public string Theme { get; set; }
    }
}
