using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

namespace Turochkin50321.Tests;

public class CartTests
{
    [Fact]
    public void AddToCart_WhenSameModelAddedTwice_IncreasesQuantityAndTotals()
    {
        var cart = new Cart();
        var model = new EquipmentModel
        {
            Id = 1,
            Name = "Model A",
            Description = "Description",
            Power = 50,
            CategoryId = 1
        };

        cart.AddToCart(model);
        cart.AddToCart(model);

        Assert.Single(cart.CartItems);
        Assert.Equal(2, cart.CartItems[1].Qty);
        Assert.Equal(2, cart.Count);
        Assert.Equal(100d, cart.TotalPower);
    }

    [Fact]
    public void RemoveItems_RemovesSelectedModel()
    {
        var cart = new Cart();
        cart.AddToCart(new EquipmentModel
        {
            Id = 1,
            Name = "Model A",
            Description = "Description",
            Power = 50,
            CategoryId = 1
        });

        cart.RemoveItems(1);

        Assert.Empty(cart.CartItems);
        Assert.Equal(0, cart.Count);
        Assert.Equal(0d, cart.TotalPower);
    }

    [Fact]
    public void ClearAll_RemovesAllCartItems()
    {
        var cart = new Cart();

        cart.AddToCart(new EquipmentModel
        {
            Id = 1,
            Name = "Model A",
            Description = "Description",
            Power = 50,
            CategoryId = 1
        });

        cart.AddToCart(new EquipmentModel
        {
            Id = 2,
            Name = "Model B",
            Description = "Description",
            Power = 60,
            CategoryId = 1
        });

        cart.ClearAll();

        Assert.Empty(cart.CartItems);
        Assert.Equal(0, cart.Count);
        Assert.Equal(0d, cart.TotalPower);
    }
}
