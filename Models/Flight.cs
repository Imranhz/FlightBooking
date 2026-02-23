using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Models
{
    public class Flight
    {
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Please enter a flight number.")]
        public string FlightNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a departure city.")]
        public string From { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a destination city.")]
        public string To { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a date.")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter a price.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal? Price { get; set; }
    }
}
