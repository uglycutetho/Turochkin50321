using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Domain.Models
{
    public class CartItem
    {
        public EquipmentModel Item { get; set; }
        public int Qty { get; set; }
    }
}
