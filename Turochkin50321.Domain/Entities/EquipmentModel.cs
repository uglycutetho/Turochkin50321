using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Turochkin50321.Domain.Entities;

public class EquipmentModel
{
    public int Id { get; set; }          // id аппарата
    public string Name { get; set; }     // название модели
    public string Description { get; set; } // описание
    public int Power { get; set; }              // мощность, кВт 

    public int? ManufacturerId { get; set; } // производитель

    public Manufacturer? ManufacturerEntity { get; set; }

    public string? Image { get; set; }     // картинка

    public int CategoryId { get; set; }    // тип аппарата
    
    //[JsonIgnore]
    public Category? Category { get; set; }
}
