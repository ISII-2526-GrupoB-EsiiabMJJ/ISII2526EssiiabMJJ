using AppForSEII2526.API.DTOs.DeviceDTOs;
using AppForSEII2526.API.DTOs.DeviceDTOs.DevideRentalDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net;

namespace AppForSEII2526.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DeviceController> _logger;

        public DeviceController(ApplicationDbContext context, ILogger<DeviceController> logger)
        {
            _context = context;
            _logger = logger;
        }


        //-------------------------------------------------
        // GET: api/Device/rental
        // Lista todos los dispositivos filtrando por precio o modelo
        //-------------------------------------------------
        [HttpGet("rental")]
        [ProducesResponseType(typeof(IList<DeviceRentalDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetDeviceForRental(
            double? price,
            string? model)
        {
            var devices = await _context.Device
                .Include(d => d.Model)
                .Include(d => d.RentedDevices)
                    .ThenInclude(rd => rd.Rent)
                .Where(d =>
                    (price == null || d.priceForRent == price) &&
                    (model == null || d.Model.NameModel.ToLower().Contains(model.ToLower()))
                )
                .OrderBy(d => d.Brand)
                .Select(d => new DeviceRentalDTO(
                    d.Id,
                    d.Year,
                    d.priceForRent,
                    d.Name,
                    d.Model.NameModel,
                    d.Color,
                    d.Brand,
                    d.quantityForRent))
                .ToListAsync();

            return Ok(devices);
        }


        //-------------------------------------------------
        // GET: api/Device/rentalByDate
        // Filtra dispositivos disponibles entre dos fechas
        //-------------------------------------------------
        [HttpGet("rentalByDate")]
        [ProducesResponseType(typeof(IList<DeviceRentalDTO>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> GetDeviceForRentalByDate(DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
            {
                return BadRequest(new ValidationProblemDetails
                {
                    Title = "Invalid date range",
                    Status = (int)HttpStatusCode.BadRequest,
                    Detail = "fromDate must be earlier than toDate"
                });
            }

            var devices = await _context.Device
                .Include(d => d.Model)
                .Include(d => d.RentedDevices)
                    .ThenInclude(rd => rd.Rent)
                .Where(d => d.RentedDevices
                        .All(rd => rd.Rent.RentalDateTo < fromDate || rd.Rent.RentalDateFrom > toDate))
                .OrderBy(d => d.Brand)
                .Select(d => new DeviceRentalDTO(
                    d.Id,
                    d.Year,
                    d.priceForRent,
                    d.Name,
                    d.Model.NameModel,
                    d.Color,
                    d.Brand,
                    d.quantityForRent))
                .ToListAsync();

            return Ok(devices);
        }

        [HttpGet]
        [Route("[action]")]
        [ProducesResponseType(typeof(IList<DeviceForPurchaseDTO>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<DeviceForPurchaseDTO>>> GetDevicesForPurchase(
            string? name,
            string? color)
        {
            if (!string.IsNullOrEmpty(name))
                name = name.Trim().ToLower();

            if (!string.IsNullOrEmpty(color))
                color = color.Trim().ToLower();

            var query = _context.Device
                .Include(d => d.Model)
                .Where(d => d.quantityForPurchase > 0);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.Name.ToLower().Contains(name));

            if (!string.IsNullOrWhiteSpace(color))
                query = query.Where(d => d.Color.ToLower().Contains(color));

            var devices = await query
                .OrderBy(d => d.Name)
                .Select(d => new DeviceForPurchaseDTO(
                    d.Id,
                    d.Name,
                    d.priceForPurchase,
                    d.Brand,
                    d.Model.NameModel,
                    d.Color))
                .ToListAsync();

            return Ok(devices);
        }
    }
}
