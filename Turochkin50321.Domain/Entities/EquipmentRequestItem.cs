using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Turochkin50321.Domain.Entities;

public class EquipmentRequestItem
{
    public int Id { get; set; }

    public int EquipmentRequestId { get; set; }

    [JsonIgnore]
    public EquipmentRequest? EquipmentRequest { get; set; }

    // Сохраняем Id модели
    public int EquipmentModelId { get; set; }

    // И название на момент оформления заявки
    public string EquipmentModelName { get; set; } = string.Empty;

    public int Quantity { get; set; }
}
