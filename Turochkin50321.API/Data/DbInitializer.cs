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

using Microsoft.EntityFrameworkCore;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Data;

public static class DbInitializer
{
    public static async Task SetupData(WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var manufacturers = new List<Manufacturer>
        {
            new Manufacturer
            {
                Name = "Siemens Healthineers",
                Country = "Germany",
                Website = "https://www.siemens-healthineers.com",
                ContactInfo = "Siemens Healthineers AG, Siemensstr. 3, 91301 Forchheim, Germany"
            },

            new Manufacturer
            {
                Name = "Philips",
                Country = "Netherlands",
                Website = "https://www.philips.com/healthcare",
                ContactInfo = "Поддержка медицинского оборудования Philips Healthcare"
            },

            new Manufacturer
            {
                Name = "GE Healthcare",
                Country = "USA",
                Website = "https://www.gehealthcare.com",
                ContactInfo = "Служба поддержки медицинского оборудования GE HealthCare"
            },

            new Manufacturer
            {
                Name = "Shimadzu",
                Country = "Japan",
                Website = "https://www.shimadzu.com",
                ContactInfo = "Shimadzu Medical Systems — отдел продаж и сервисного обслуживания"
            },

            new Manufacturer
            {
                Name = "Canon Medical",
                Country = "Japan",
                Website = "https://global.medical.canon",
                ContactInfo = "Canon Medical Systems — продажи и сервис медицинского оборудования"
            },

            new Manufacturer
            {
                Name = "Hologic",
                Country = "USA",
                Website = "https://www.hologic.com",
                ContactInfo = "Hologic — поддержка и сервис медицинского оборудования"
            },

            new Manufacturer
            {
                Name = "Planmeca",
                Country = "Finland",
                Website = "https://www.planmeca.com",
                ContactInfo = "Planmeca — продажи, техническая поддержка и сервис"
            },

            new Manufacturer
            {
                Name = "Carestream",
                Country = "USA",
                Website = "https://www.carestream.com",
                ContactInfo = "Carestream — медицинские и стоматологические системы визуализации"
            }
        };

        var existingManufacturers =
            await db.Manufacturers.ToListAsync();

        foreach (var manufacturer in manufacturers)
        {
            var existing = existingManufacturers
                .FirstOrDefault(m => m.Name == manufacturer.Name);

            if (existing == null)
            {
                await db.Manufacturers.AddAsync(manufacturer);
            }
            else
            {
                existing.Country = manufacturer.Country;
                existing.Website = manufacturer.Website;
                existing.ContactInfo = manufacturer.ContactInfo;
            }
        }

        await db.SaveChangesAsync();



        var equipmentStatuses = new List<EquipmentStatus>
{
    new EquipmentStatus
    {
        Name = "На складе",
        Description = "Оборудование поступило и находится на складе",
        IsActive = true
    },

    new EquipmentStatus
    {
        Name = "Поставлено",
        Description = "Оборудование передано медицинской организации",
        IsActive = true
    },

    new EquipmentStatus
    {
        Name = "В эксплуатации",
        Description = "Оборудование введено в эксплуатацию и используется по назначению",
        IsActive = true
    },

    new EquipmentStatus
    {
        Name = "На техническом обслуживании",
        Description = "Оборудование проходит плановое или внеплановое техническое обслуживание",
        IsActive = true
    },

    new EquipmentStatus
    {
        Name = "В ремонте",
        Description = "Оборудование временно выведено из эксплуатации для проведения ремонтных работ",
        IsActive = true
    },

    new EquipmentStatus
    {
        Name = "Выведено из эксплуатации",
        Description = "Эксплуатация оборудования прекращена",
        IsActive = true
    },

    new EquipmentStatus
    {
        Name = "Списано",
        Description = "Оборудование окончательно списано и больше не используется",
        IsActive = true
    }
};

        var existingStatuses =
            await db.EquipmentStatuses.ToListAsync();

        foreach (var status in equipmentStatuses)
        {
            var existing = existingStatuses
                .FirstOrDefault(s => s.Name == status.Name);

            if (existing == null)
            {
                await db.EquipmentStatuses.AddAsync(status);
            }
            else
            {
                existing.Description = status.Description;
                existing.IsActive = status.IsActive;
            }
        }

        await db.SaveChangesAsync();

    }
}
