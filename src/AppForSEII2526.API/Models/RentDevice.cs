using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppForSEII2526.API.Models
{
    public class RentDevice
    {
      
       

        public Device Device { get; set; }
        public int DeviceId { get; set; }

        public Rental Rent { get; set; }
        public int RentId { get; set; }  

      

        [Required]
        public double Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public RentDevice() { }

        public RentDevice(Device device, Rental rent)
        {
            Device = device;
            DeviceId = device.Id;
            Rent = rent;
            RentId = rent.Id;
        }

        public RentDevice(int deviceId, Rental rental, double price, int quantity)
        {
            DeviceId = deviceId; 
            Rent = rental;
            Price = price;
            Quantity = quantity;
        }

        

        public override bool Equals(object? obj)
        {
            return obj is RentDevice item &&
                   EqualityComparer<Device>.Default.Equals(Device, item.Device) &&
                   Price == item.Price &&
                   Quantity == item.Quantity &&
                   DeviceId == item.DeviceId;
        }
    }
}
