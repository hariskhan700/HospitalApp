using System.Linq;
using System.Web.Mvc;
using HospitalApp.Models;
using HospitalApp.ViewModels;

namespace HospitalApp.Controllers
{
    public class HomeController : Controller
    {
        private HospitalContext db = new HospitalContext();

        public ActionResult Index()
        {
            var activeAdmissions = db.Admissions.Where(a => a.Status == "Active").ToList();

            var model = new DashboardViewModel
            {
                TotalPatients    = db.Patients.Count(),
                TotalDoctors     = db.Doctors.Count(),
                ActiveAdmissions = activeAdmissions.Count,
                PendingDischarges = db.Admissions.Count(a => a.Status == "Active" && a.DischargeDate != null),

                GeneralOccupied  = activeAdmissions.Count(a => a.Ward == "General"),
                ICUOccupied      = activeAdmissions.Count(a => a.Ward == "ICU"),
                MaternityOccupied = activeAdmissions.Count(a => a.Ward == "Maternity"),
                PediatricOccupied = activeAdmissions.Count(a => a.Ward == "Pediatric"),
            };

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
