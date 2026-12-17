namespace AppForSEII2526.API.DTOs.RentalDTOSs
{

    public class RentalItemDTO
    {
        public RentalItemDTO()
        {
        }
        public RentalItemDTO(int deviceID, 
            string name,
            string brand, 
            string model,
            int year,
            string color, 
            double priceForRent, 
            int quantityForRent)
        {
            DeviceID = deviceID;
            Name = name;
            Brand = brand;
            Model = model;
            Year = year;
            Color = color;
            PriceForRent = priceForRent;
            QuantityForRent = quantityForRent;
         
        }

        public int DeviceID { get; set; }

        public double PriceForRent { get; set; }

        public int QuantityForRent { get; set; }

        [JsonIgnore]
        public string? Description { get; set; }

        //MODIFICACION SPRINT 2
        //[JsonIgnore]
        public string? Color { get; set; }

        [JsonIgnore]
        public string? Name { get; set; }

        [JsonIgnore]
        public string? Brand { get; set; }

        [JsonIgnore]
        public int? Year { get; set; }

        public string Model { get; set; } = string.Empty;

        public override bool Equals(object? obj)
        {
            return obj is RentalItemDTO dTO &&
                   DeviceID == dTO.DeviceID &&
                  Color == dTO.Color &&
                  Name == dTO.Name &&
                  Year == dTO.Year &&   
                    Brand == dTO.Brand &&
                   PriceForRent == dTO.PriceForRent &&
                   Model == dTO.Model &&
                   QuantityForRent == dTO.QuantityForRent;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                DeviceID, 
                PriceForRent,
                Color, 
                Model,
                Name,
                Brand,
                Year, 
                QuantityForRent);
        }
    }
}
