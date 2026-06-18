//using Microsoft.EntityFrameworkCore;
//using Turochkin50321.Domain.Entities;

//namespace Turochkin50321.API.Data;

//public static class DbInitializer
//{
//    public static async Task SetupData(WebApplication app)
//    {
//        using var scope = app.Services.CreateScope();

//        using var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

//        if(!db.Categories.Any())
//        {
//            List<Category> categories = [

//                new Category { Name = "Стационарные", NormalizedName = "stationary" },
//                new Category { Name = "Мобильные", NormalizedName = "mobile" },
//                new Category { Name = "Аппараты КТ", NormalizedName = "ct" },
//                new Category { Name = "Маммографы", NormalizedName = "mm" },
//                new Category { Name = "Дентальные", NormalizedName = "dental" },
//            ];

//            await db.Categories.AddRangeAsync(categories);
//            await db.SaveChangesAsync();
//        }

//        if (!db.XRays.Any())
//        {
//            var _categories = db.Categories.AsNoTracking().ToList();
//            var xrays = new List<XRay>
//            {
//                new XRay
//                {

//                    Name = "Philips DigitalDiagnost",
//                    Description = "Стационарный цифровой рентгеновский аппарат",
//                    Manufacturer = "Philips",
//                    Power = 65,
//                    Image = "https://localhost:7002/Images/philips.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("stationary"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Siemens Multix",
//                    Description = "Высокопроизводительный стационарный комплекс",
//                    Manufacturer = "Siemens",
//                    Power = 80,
//                    Image = "https://localhost:7002/Images/siemens.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("stationary"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Mobilett Mira",
//                    Description = "Передвижной палатный рентгеновский аппарат",
//                    Manufacturer = "Siemens",
//                    Power = 32,
//                    Image = "https://localhost:7002/Images/mobilett.png",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("mobile"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Revolution CT",
//                    Description = "Компьютерный томограф",
//                    Manufacturer = "GE Healthcare",
//                    Power = 100,
//                    Image = "https://localhost:7002/Images/ct1.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("ct"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Shimadzu MobileDaRt Evolution",
//                    Description = "Портативный мобильный рентген с цифровой обработкой",
//                    Manufacturer = "Shimadzu",
//                    Power = 28,
//                    Image = "https://localhost:7002/Images/mobile2.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("mobile"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Siemens Ysio Max",
//                    Description = "Премиальный стационарный рентген-аппарат",
//                    Manufacturer = "Siemens",
//                    Power = 90,
//                    Image = "https://localhost:7002/Images/siemens2.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("stationary"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Canon Aquilion PRIME SP",
//                    Description = "Многосрезовый КТ-сканер для диагностики",
//                    Manufacturer = "Canon Medical",
//                    Power = 110,
//                    Image = "https://localhost:7002/Images/ct2.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("ct"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Hologic Selenia Dimensions",
//                    Description = "Цифровой маммограф высокого разрешения для ранней диагностики",
//                    Manufacturer = "Hologic",
//                    Power = 45,
//                    Image = "https://localhost:7002/Images/mammograph1.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("mm"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Siemens Mammomat Inspiration",
//                    Description = "Современный маммограф с низкой дозой облучения",
//                    Manufacturer = "Siemens",
//                    Power = 50,
//                    Image = "https://localhost:7002/Images/mammograph2.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("mm"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Planmeca ProMax 3D",
//                    Description = "Дентальный 3D томограф для стоматологии",
//                    Manufacturer = "Planmeca",
//                    Power = 30,
//                    Image = "https://localhost:7002/Images/dental1.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("dental"))!.Id
//                },

//                new XRay
//                {

//                    Name = "Carestream CS 8100",
//                    Description = "Компактный дентальный рентген-аппарат",
//                    Manufacturer = "Carestream",
//                    Power = 25,
//                    Image = "https://localhost:7002/Images/dental2.jpg",
//                    CategoryId = _categories
//                        .Find(c => c.NormalizedName.Equals("dental"))!.Id
//                }

                
//            };

//            await db.XRays.AddRangeAsync(xrays);
//            await db.SaveChangesAsync();
//        }
//    }
//}
