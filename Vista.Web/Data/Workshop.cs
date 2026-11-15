using System.ComponentModel.DataAnnotations;
using Vista.Web.Data;
using Vista.Web.Data.Vista.Web.Data;

namespace Vista.Web.Data
{

    public class Workshop
    {

        public int WorkshopId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public DateTime DateAndTime { get; set; }

        [Required]
        public string CategoryCode { get; set; } = string.Empty;

        public string? BookingRef { get; set; }

        public List<WorkshopStaff>? Staff { get; set; }

        public Workshop()
        {
        }

        public Workshop(int workshopId, string name, DateTime dateAndTime, 
                                string categoryCode)
        {
            WorkshopId = workshopId;
            Name = name;
            DateAndTime = dateAndTime;
            CategoryCode = categoryCode;
        }

    }
}
