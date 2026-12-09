using AppForMovies.UT;
using AppForSEII2526.API.Controllers;
using AppForSEII2526.API.DTOs.RentalDTOSs;
using AppForSEII2526.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII2526.UT.RentalsController_test
{
    public class GetRentals_test : AppForSEII25264SqliteUT
    {
      
        public GetRentals_test()
        {
            var models = new List<Model>()
            {
                new Model(1,"NVIDIA GeForce RTX 5090"),
                new Model(2,"NVIDIA GeForce RTX 5080"),
                new Model(3,"NVIDIA GeForce RTX 4080 Ti"),
                new Model(1003,"NVIDIA GeForce RTX 5070")
            };

            var devices = new List<Device>()
            {
                new Device(1, 2025, QualityType.Hight, 3, 5, 59.99, 2199.99, "RTX 5090 Founders Edition","Negro","NVIDIA","Máximo rendimiento en gaming 8K y tareas de IA", models[0], new List<RentDevice>(), new List<ReviewItem>(), new List<PurchaseItem>()),
                new Device(2, 2025, QualityType.Medium, 8, 22, 49.99, 1699.99, "RTX 5080 Gaming Pro","Plata","MSI","Ideal para gaming 4K con DLSS 4.0", models[1], new List<RentDevice>(), new List<ReviewItem>(), new List<PurchaseItem>()),
                new Device(3, 2025, QualityType.Low, 6, 12, 39.99, 1299.99, "RTX 4080 Ti Dual Fan","Blanco","Gigabyte","Excelente rendimiento en 1440p y eficiencia térmica", models[2], new List<RentDevice>(), new List<ReviewItem>(), new List<PurchaseItem>()),
                new Device(4, 2025, QualityType.MediumHight, 5, 10, 64.99, 2299.99, "RTX 5090 OC Edition","Negro/Rojo","ASUS","Versión overclockeada con triple ventilador", models[0], new List<RentDevice>(), new List<ReviewItem>(), new List<PurchaseItem>())
            };

            var user = new ApplicationUser("2", "Jaime", "Cátedra", "jaime.catedra@uclm.es");

            /*var rentDevices = new List<RentDevice>();
            // Se añaden los primeros 2 dispositivos como ítems de alquiler al setup
            foreach (var device in devices.Take(2))
            {
                var rd = new RentDevice
                {
                    Device = device,
                    DeviceId = device.Id,
                    Price = device.priceForRent,
                    Quantity = 1
                };
                rentDevices.Add(rd);
            }*/
            var rentDevices = new List<RentDevice>();

            var rd1 = new RentDevice
            {
                Device = devices[0], // RTX 5090
                DeviceId = devices[0].Id,
                Price = devices[0].priceForRent,
                Quantity = 2
            };

            var rd2 = new RentDevice
            {
                Device = devices[1], // RTX 5080
                DeviceId = devices[1].Id,
                Price = devices[1].priceForRent,
                Quantity = 4
            };

            rentDevices.Add(rd1);
            rentDevices.Add(rd2);

            var rental = new Rental(
                name: "Jaime",
                surname: "Cátedra",
                applicationUser: user,
                deliveryAddress: "Calle Luna 45",
               
                rentalDate: DateTime.Parse("2025-11-01"),
                paymentMethod: PaymentMethodTypes.CreditCard,
                rentalDateFrom: DateTime.Parse("2025-11-01"),
                rentalDateTo: DateTime.Parse("2025-11-04"),
                totalPrice: 300.48,
                rentalItems: rentDevices
            );

            foreach (var rd in rentDevices)
            {
                rd.Rent = rental;
       
                rd.Price = rd.Price;
                rd.Quantity = rd.Quantity;
            }

            _context.Add(user);
            _context.AddRange(models);
            _context.AddRange(devices);
            _context.Add(rental);
            _context.SaveChanges();
        }

        
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetRental_NotFound_test()
        {
            var mock = new Mock<ILogger<RentalsController>>();
            ILogger<RentalsController> logger = mock.Object;

            var controller = new RentalsController(_context, logger);
            var result = await controller.GetRental(0); 
            Assert.IsType<NotFoundResult>(result);
        }

       
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetRental_Found_test()
        {
            var mock = new Mock<ILogger<RentalsController>>();
            ILogger<RentalsController> logger = mock.Object;

            var controller = new RentalsController(_context, logger);
            var rental = _context.Rental.First();
           
            var expectedRental = new RentalDetailDTO(
                rental.Id,
                DateTime.Parse("2025-11-01"),
                "Jaime",
                "Cátedra",
                "Calle Luna 45",
                PaymentMethodTypes.CreditCard,
                DateTime.Parse("2025-11-01"),
                DateTime.Parse("2025-11-04"),
                new List<RentalItemDTO>()
            );

          
           
            expectedRental.RentalItems.Add(new RentalItemDTO(
                1,
                "RTX 5090 Founders Edition",    // Name
                "NVIDIA",                       // Brand
                "NVIDIA GeForce RTX 5090",      // Model
                2025,                           // Year
                "Negro",                        // Color
                59.99,                          // PriceForRent
                2                               // QuantityForRent
            ));

                        expectedRental.RentalItems.Add(new RentalItemDTO(
                            2,
                            "RTX 5080 Gaming Pro",          // Name
                            "MSI",                          // Brand
                            "NVIDIA GeForce RTX 5080",      // Model
                            2025,                           // Year
                            "Plata",                        // Color
                            49.99,                          // PriceForRent
                            4                               // QuantityForRent
                        ));



            var result = await controller.GetRental(rental.Id);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualRental = Assert.IsType<RentalDetailDTO>(okResult.Value);

           
            Assert.Equal(expectedRental, actualRental);
        }
    }
}