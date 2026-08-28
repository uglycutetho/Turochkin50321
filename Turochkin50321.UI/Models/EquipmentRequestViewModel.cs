using System.ComponentModel.DataAnnotations;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.UI.Models;

public class EquipmentRequestViewModel
{
    [Required(ErrorMessage = "Укажите организацию")]
    public string Organization { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите контактное лицо")]
    public string ContactPerson { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите телефон")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите e-mail")]
    [EmailAddress(ErrorMessage = "Некорректный e-mail")]
    public string Email { get; set; } = string.Empty;

    public string? Comment { get; set; }

    public Dictionary<int, CartItem> CartItems { get; set; } = new();
}