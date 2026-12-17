using AppForMovies.UT;
using AppForSEII2526.API.Controllers;
using AppForSEII2526.API.DTOs.RentalDTOSs;
using AppForSEII2526.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII2526.UT.RentalsController_test
{
    public class PostRentals_test : AppForSEII25264SqliteUT
    {
        private const string _userName = "Jaime";
        private const string _customerNameSurname = "Cátedra";
        private const string _deliveryAddress = "Calle Luna 45";

        private const string _device1Name = "RTX 5090 Founders Edition";
        private const string _device2Name = "RTX 5080 Gaming Pro";
        private const string _model1Name = "NVIDIA GeForce RTX 5090";
        private const string _model2Name = "NVIDIA GeForce RTX 5080";

        private const string _color1 = "Negro";
        private const string _color2 = "Plata";
        public PostRentals_test()
        {
            var models = new List<Model>()
            {
                new Model(1, _model1Name),
                new Model(2, _model2Name)
            };

            var devices = new List<Device>()
            {
                new Device(1, 2025, QualityType.Hight, 3, 5, 59.99, 2199.99, _device1Name, "Negro", "NVIDIA", "Máximo rendimiento en gaming 8K y tareas de IA", models[0], new List<RentDevice>(), new List<ReviewItem>(), new List<PurchaseItem>()),
                new Device(2, 2025, QualityType.Medium, 8, 22, 49.99, 1699.99, _device2Name, "Plata", "MSI", "Ideal para gaming 4K con DLSS 4.0", models[1], new List<RentDevice>(), new List<ReviewItem>(), new List<PurchaseItem>())
            };

            var user = new ApplicationUser("2", "Jaime", "Cátedra", _userName);

            var rentDevices = new List<RentDevice>();
            foreach (var device in devices)
            {
                var rd = new RentDevice
                {
                    Device = device,
                    DeviceId = device.Id,
                    Price = device.priceForRent,
                    Quantity = device.quantityForRent
                };
                rentDevices.Add(rd);
            }

            var rental = new Rental(
                name: "Jaime",
                surname: "Cátedra",
                applicationUser: user,
                deliveryAddress: _deliveryAddress,
                //id: 2,
                rentalDate: DateTime.Now,
                paymentMethod: PaymentMethodTypes.CreditCard,
                rentalDateFrom: DateTime.Today.AddDays(2),
                rentalDateTo: DateTime.Today.AddDays(5),
                totalPrice: rentDevices.Sum(rd => rd.Price * rd.Quantity * (DateTime.Today.AddDays(5) - DateTime.Today.AddDays(2)).Days),
                rentalItems: rentDevices
            );
           /*
            foreach (var rd in rentDevices)
            {
                rd.Rent = rental;
                rd.RentId = rental.Id;
            }*/

            _context.Add(user);
            _context.AddRange(models);
            _context.AddRange(devices);
            _context.Add(rental);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateRental_Success_test()
        {
            var mock = new Mock<ILogger<RentalsController>>();
            var logger = mock.Object;
            var controller = new RentalsController(_context, logger);

            
            var rentalDTO = new RentalForCreateDTO(
                2,
                _userName,
                _customerNameSurname,
                _deliveryAddress,
                PaymentMethodTypes.CreditCard,
                DateTime.Today.AddDays(2),
                DateTime.Today.AddDays(5),
                new List<RentalItemDTO>()
                {
                    new RentalItemDTO(
                        1,                          // DeviceID
                        _device1Name,               // Name
                        "NVIDIA",                   // Brand
                        _model1Name,                // Model
                        2025,                       // Year
                        _color1,                    // Color
                        59.99,                      // PriceForRent
                        2                           // QuantityForRent
                    )
                }
            );

            var expectedRental = new RentalDetailDTO(
                            2,
                            DateTime.Now,
                            _userName,
                            _customerNameSurname,
                            _deliveryAddress,
                            PaymentMethodTypes.CreditCard,
                            DateTime.Today.AddDays(2),
                            DateTime.Today.AddDays(5),
                            new List<RentalItemDTO>()
                            {
                    new RentalItemDTO(
                        1,
                        _device1Name,
                        "NVIDIA",
                        _model1Name,
                        2025,
                        _color1,
                        59.99,
                        2
                    )
                            }
            );

            var result = await controller.CreateRental(rentalDTO);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var actualRental = Assert.IsType<RentalDetailDTO>(createdResult.Value);
            Assert.Equal(expectedRental, actualRental);
        }

        //MODIFICACION SPRINT 2
        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task CreateRental_Fail_test()
        {
            var mock = new Mock<ILogger<RentalsController>>();
            var logger = mock.Object;
            var controller = new RentalsController(_context, logger);


            var rentalDTO = new RentalForCreateDTO(
                2,
                _userName,
                _customerNameSurname,
                _deliveryAddress,
                PaymentMethodTypes.CreditCard,
                DateTime.Today.AddDays(2),
                DateTime.Today.AddDays(5),
                new List<RentalItemDTO>()
                {
                    new RentalItemDTO(
                        1,                          // DeviceID
                        _device1Name,               // Name
                        "NVIDIA",                   // Brand
                        _model1Name,                // Model
                        2025,                       // Year
                        "Azul",                    // Color
                        59.99,                      // PriceForRent
                        2                           // QuantityForRent
                    )
                }
            );

           

            var result = await controller.CreateRental(rentalDTO);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            var error = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
            var error_expected = "Error en el color. Por favor, introduce un color válido";
            Assert.Equal(error_expected, error.Errors["Color"][0]);
        }


    }
}
/*{
  "rentalDateFrom": "2027-11-30T00:00:00",
  "rentalDateTo": "2027-12-05T00:00:00",
  "deliveryAddress": "Av. españa 31",
  "customerUserName": "jaime@uclm.es",
  "customerNameSurname": "Jaime Cátedra",
  "rentalItems": [
    {
      "deviceID": 2,
      "priceForRent": 49.99,
      "quantityForRent": 2,
      "model": "NVIDIA GeForce RTX 5080"
    },
    {
      "deviceID": 3,
      "priceForRent": 39.99,
       "quantityForRent": 2,
      "model": "NVIDIA GeForce RTX 4080 Ti"
    },
    {
      "deviceID": 4,
      "priceForRent": 64.99,
       "quantityForRent": 2,   
      "model": "NVIDIA GeForce RTX 5090"
    }
  ],
  "paymentMethod": "Cash"
}*/
