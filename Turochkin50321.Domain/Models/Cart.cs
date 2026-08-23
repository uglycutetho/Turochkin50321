using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.Domain.Models
{
    public class Cart
    {
        public Dictionary<int, CartItem> CartItems { get; set; } = new();

        public void AddToCart(EquipmentModel equipmentModel)
        {
            if (CartItems.ContainsKey(equipmentModel.Id))
            {
                CartItems[equipmentModel.Id].Qty++;
            }
            else
            {
                CartItems.Add(equipmentModel.Id, new CartItem
                {
                    Item = equipmentModel,
                    Qty = 1
                });
            }
        }

        public void RemoveItems(int id)
        {
            CartItems.Remove(id);
        }

        public void ClearAll()
        {
            CartItems.Clear();
        }

        public int Count => CartItems.Sum(x => x.Value.Qty);

        public double TotalCalories =>
            CartItems.Sum(x => x.Value.Item.Power * x.Value.Qty);
    }
}
