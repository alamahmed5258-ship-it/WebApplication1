namespace WebApplication1.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}