using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class EquipmentRequest
{
    public int Id { get; set; }

    // Пользователь, создавший заявку
    public string? UserEmail { get; set; }

    // Организация
    public string Organization { get; set; } = string.Empty;

    // Контактное лицо
    public string ContactPerson { get; set; } = string.Empty;

    // Телефон
    public string Phone { get; set; } = string.Empty;

    // E-mail для связи
    public string Email { get; set; } = string.Empty;

    // Дополнительный комментарий
    public string? Comment { get; set; }

    // Дата создания заявки
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Статус заявки
    // Новая / В обработке / Одобрена / Отклонена
    public string Status { get; set; } = "Новая";

    // Выбранное оборудование
    public List<EquipmentRequestItem> Items { get; set; } = new();
}
