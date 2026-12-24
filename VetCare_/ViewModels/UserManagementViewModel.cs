
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VetCare_.ViewModels
{
    public class UserManagementViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Rol seçiniz.")]
        public string Role { get; set; } = string.Empty;

        public string? Password { get; set; }

        public int? OwnerId { get; set; }

        public List<SelectListItem> Owners { get; set; } = new();
    }
}
