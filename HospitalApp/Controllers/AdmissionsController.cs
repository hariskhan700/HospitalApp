using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using HospitalApp.Models;

namespace HospitalApp.Controllers
{
    public class AdmissionsController : Controller
    {
        private HospitalContext db = new HospitalContext();

        // Ward capacities
        private int GetCapacity(string ward)
        {
            switch (ward)
            {
                case "General": return 20;
                case "ICU": return 10;
                case "Maternity": return 15;
                case "Pediatric": return 12;
                default: return 0;
            }
        }

        // GET: Admissions
        public ActionResult Index()
        {
            var admissions = db.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AdmissionDate)
                .ToList();
            return View(admissions);
        }

        // GET: Admissions/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var admission = db.Admissions.Include(a => a.Patient).Include(a => a.Doctor).FirstOrDefault(a => a.AdmissionId == id);
            if (admission == null) return HttpNotFound();
            return View(admission);
        }

        // GET: Admissions/Create
        public ActionResult Create()
        {
            ViewBag.PatientId = new SelectList(db.Patients.OrderBy(p => p.FullName), "PatientId", "FullName");
            ViewBag.DoctorId  = new SelectList(db.Doctors.Where(d => d.IsAvailable).OrderBy(d => d.FullName), "DoctorId", "FullName");
            ViewBag.Wards     = new SelectList(new[] { "General", "ICU", "Maternity", "Pediatric" });
            return View();
        }

        // POST: Admissions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Admission admission)
        {
            if (ModelState.IsValid)
            {
                // Check if this bed is already occupied in the same ward
                bool bedTaken = db.Admissions.Any(a =>
                    a.Ward == admission.Ward &&
                    a.BedNumber == admission.BedNumber &&
                    a.Status == "Active");

                if (bedTaken)
                {
                    ModelState.AddModelError("BedNumber", "This bed is already occupied. Please choose a different bed number.");
                }
                else
                {
                    admission.AdmissionDate = DateTime.Now;
                    admission.Status = "Active";
                    db.Admissions.Add(admission);
                    db.SaveChanges();
                    TempData["Success"] = "Patient admitted successfully!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.PatientId = new SelectList(db.Patients.OrderBy(p => p.FullName), "PatientId", "FullName", admission.PatientId);
            ViewBag.DoctorId  = new SelectList(db.Doctors.Where(d => d.IsAvailable).OrderBy(d => d.FullName), "DoctorId", "FullName", admission.DoctorId);
            ViewBag.Wards     = new SelectList(new[] { "General", "ICU", "Maternity", "Pediatric" }, admission.Ward);
            return View(admission);
        }

        // GET: Admissions/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var admission = db.Admissions.Find(id);
            if (admission == null) return HttpNotFound();

            ViewBag.PatientId = new SelectList(db.Patients.OrderBy(p => p.FullName), "PatientId", "FullName", admission.PatientId);
            ViewBag.DoctorId  = new SelectList(db.Doctors.OrderBy(d => d.FullName), "DoctorId", "FullName", admission.DoctorId);
            ViewBag.Wards     = new SelectList(new[] { "General", "ICU", "Maternity", "Pediatric" }, admission.Ward);
            ViewBag.Statuses  = new SelectList(new[] { "Active", "Discharged" }, admission.Status);
            return View(admission);
        }

        // POST: Admissions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Admission admission)
        {
            if (ModelState.IsValid)
            {
                // If marking as discharged, set today as discharge date
                if (admission.Status == "Discharged" && admission.DischargeDate == null)
                    admission.DischargeDate = DateTime.Today;

                db.Entry(admission).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Admission record updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.PatientId = new SelectList(db.Patients.OrderBy(p => p.FullName), "PatientId", "FullName", admission.PatientId);
            ViewBag.DoctorId  = new SelectList(db.Doctors.OrderBy(d => d.FullName), "DoctorId", "FullName", admission.DoctorId);
            ViewBag.Wards     = new SelectList(new[] { "General", "ICU", "Maternity", "Pediatric" }, admission.Ward);
            ViewBag.Statuses  = new SelectList(new[] { "Active", "Discharged" }, admission.Status);
            return View(admission);
        }

        // GET: Admissions/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var admission = db.Admissions.Include(a => a.Patient).Include(a => a.Doctor).FirstOrDefault(a => a.AdmissionId == id);
            if (admission == null) return HttpNotFound();
            return View(admission);
        }

        // POST: Admissions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var admission = db.Admissions.Find(id);
            db.Admissions.Remove(admission);
            db.SaveChanges();
            TempData["Success"] = "Admission record deleted successfully!";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
