using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;


namespace WebApplication1.Controllers
{
    public class DoctorController : Controller
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? doctorName, string? specialization, int page = 1) 
        {
            int pageSize = 3; 

            var doctors = _context.Doctors.AsQueryable();

            if (!string.IsNullOrEmpty(doctorName))
            {
                doctors = doctors.Where(d => d.Name.Contains(doctorName));
            }

            if (!string.IsNullOrEmpty(specialization))
            {
                doctors = doctors.Where(d => d.Specialization.Contains(specialization));
            }

         
            int totalDoctors = doctors.Count();
            int totalPages = (int)Math.Ceiling(totalDoctors / (double)pageSize);

          
            var result = doctors
                .OrderBy(d => d.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.DoctorName = doctorName;
            ViewBag.Specialization = specialization;
            ViewBag.CurrentPage = page;     
            ViewBag.TotalPages = totalPages; 

            return View(result);
        }
        public IActionResult Create(int doctorId)
        {
            var doctor = _context.Doctors.Find(doctorId);

            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.Doctor = doctor;
            ViewBag.TimeSlots = GetTimeSlots();

            var appointment = new Appointment
            {
                DoctorId = doctorId,
                Date = DateTime.Today
            };

            return View(appointment);
        }
        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            // 1) اسم المريض لازم يتكتب
            if (string.IsNullOrWhiteSpace(appointment.PatientName))
            {
                ModelState.AddModelError("PatientName", "Please enter the patient name.");
            }

            // 2) لازم يختار وقت
            if (appointment.Time == TimeSpan.Zero)
            {
                ModelState.Remove("Time");
                ModelState.AddModelError("Time", "Please choose a time.");
            }

            // 3) التاريخ مينفعش يكون فات
            if (appointment.Date < DateTime.Today)
            {
                ModelState.AddModelError("Date", "You can't book a date in the past.");
            }

            // 4) Optional 1: من الأحد للخميس بس
            if (appointment.Date.DayOfWeek == DayOfWeek.Friday || appointment.Date.DayOfWeek == DayOfWeek.Saturday)
            {
                ModelState.AddModelError("Date", "Appointments are available from Sunday to Thursday only.");
            }

            // 5) Optional 3: منع الحجز المكرر
            bool isBooked = _context.Appointments.Any(a =>
                a.DoctorId == appointment.DoctorId &&
                a.Date == appointment.Date &&
                a.Time == appointment.Time);

            if (isBooked)
            {
                ModelState.AddModelError("Time", "This time is already booked for this doctor. Please choose another time.");
            }

            // لو فيه أي غلطة: ارجع لنفس الفورم واعرض الأخطاء
            if (!ModelState.IsValid)
            {
                ViewBag.Doctor = _context.Doctors.Find(appointment.DoctorId);
                ViewBag.TimeSlots = GetTimeSlots();
                return View(appointment);
            }

            // كله تمام: احفظ
            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            return RedirectToAction("Appointments");
        }
        public IActionResult Appointments()
        {
            var appointments = _context.Appointments
                .Include(a => a.Doctor)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Time)
                .ToList();

            return View(appointments);
        }

        private List<TimeSpan> GetTimeSlots()
        {
            var slots = new List<TimeSpan>();
            var time = new TimeSpan(9, 0, 0);   // 9:00
            var end = new TimeSpan(16, 30, 0);  // 4:30 PM

            while (time <= end)
            {
                slots.Add(time);
                time = time.Add(TimeSpan.FromMinutes(30));
            }

            return slots;
        }
    }
}