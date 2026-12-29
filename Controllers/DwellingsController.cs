using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using John_Baxter_Schilling.Data;
using John_Baxter_Schilling.Models;

namespace John_Baxter_Schilling.Controllers
{
    [Authorize]
    public class DwellingsController : Controller
    {
        private readonly Property _db;

        public DwellingsController()
        {
            _db = new Property();
        }

        // GET: Dwellings
        public ActionResult Index()
        {
            var dwellings = _db.Dwellings
                .Select(d => new DwellingViewModel
                {
                    Id = d.Id,
                    PropertyAddressNumber = d.PropertyAddressNumber,
                    Availability = d.Availability,
                    CurrentlyRented = d.CurrentlyRented,
                    PropertyStreetName = d.PropertyStreetName,
                    PropertyCity = d.PropertyCity,
                    PropertyPostalCode = d.PropertyPostalCode,
                    PropertyPurchaseAmount = d.PropertyPurchaseAmount,
                    PurchaseDate = d.PurchaseDate,
                    NamesOnLease = d.NamesOnLease,
                    PhoneNumberForTennet = d.PhoneNumberForTennet,
                    PrimaryTennetEmailAddress = d.PrimaryTennetEmailAddress,
                    CurrentMonthlyRentAmountSignedForThisDwelling = d.CurrentMonthlyRentAmountSignedForThisDwelling,
                    LeaseRenewalDate = d.LeaseRenewalDate,
                    StateAbbreviation = "KY" // Default per entity model
                })
                .ToList();

            return View(dwellings);
        }

        // GET: Dwellings/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Dwelling dwelling = _db.Dwellings.Find(id);
            if (dwelling == null)
            {
                return HttpNotFound();
            }

            var viewModel = new DwellingViewModel
            {
                Id = dwelling.Id,
                PropertyAddressNumber = dwelling.PropertyAddressNumber,
                Availability = dwelling.Availability,
                CurrentlyRented = dwelling.CurrentlyRented,
                PropertyStreetName = dwelling.PropertyStreetName,
                PropertyCity = dwelling.PropertyCity,
                PropertyPostalCode = dwelling.PropertyPostalCode,
                PropertyPurchaseAmount = dwelling.PropertyPurchaseAmount,
                PurchaseDate = dwelling.PurchaseDate,
                NamesOnLease = dwelling.NamesOnLease,
                PhoneNumberForTennet = dwelling.PhoneNumberForTennet,
                PrimaryTennetEmailAddress = dwelling.PrimaryTennetEmailAddress,
                CurrentMonthlyRentAmountSignedForThisDwelling = dwelling.CurrentMonthlyRentAmountSignedForThisDwelling,
                LeaseRenewalDate = dwelling.LeaseRenewalDate,
                StateAbbreviation = "KY"
            };

            if (viewModel == null)
            {
                return HttpNotFound();
            }

            return View(viewModel);
        }

        // GET: Dwellings/Create
        public ActionResult Create()
        {
            return View(new DwellingViewModel());
        }

        // POST: Dwellings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PropertyAddressNumber,Availability,CurrentlyRented,PropertyStreetName,PropertyCity,PropertyPostalCode,PropertyPurchaseAmount,PurchaseDate,NamesOnLease,PhoneNumberForTennet,PrimaryTennetEmailAddress,CurrentMonthlyRentAmountSignedForThisDwelling,LeaseRenewalDate,StateAbbreviation")] DwellingViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dwelling = new Dwelling
                {
                    PropertyAddressNumber = viewModel.PropertyAddressNumber,
                    Availability = viewModel.Availability,
                    CurrentlyRented = viewModel.CurrentlyRented,
                    PropertyStreetName = viewModel.PropertyStreetName,
                    PropertyCity = viewModel.PropertyCity,
                    PropertyPostalCode = viewModel.PropertyPostalCode,
                    PropertyPurchaseAmount = viewModel.PropertyPurchaseAmount,
                    PurchaseDate = viewModel.PurchaseDate,
                    NamesOnLease = viewModel.NamesOnLease,
                    PhoneNumberForTennet = viewModel.PhoneNumberForTennet,
                    PrimaryTennetEmailAddress = viewModel.PrimaryTennetEmailAddress,
                    CurrentMonthlyRentAmountSignedForThisDwelling = viewModel.CurrentMonthlyRentAmountSignedForThisDwelling
                };

                _db.Dwellings.Add(dwelling);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        // GET: Dwellings/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Dwelling dwelling = _db.Dwellings.Find(id);
            if (dwelling == null)
            {
                return HttpNotFound();
            }

            var viewModel = new DwellingViewModel
            {
                Id = dwelling.Id,
                PropertyAddressNumber = dwelling.PropertyAddressNumber,
                Availability = dwelling.Availability,
                CurrentlyRented = dwelling.CurrentlyRented,
                PropertyStreetName = dwelling.PropertyStreetName,
                PropertyCity = dwelling.PropertyCity,
                PropertyPostalCode = dwelling.PropertyPostalCode,
                PropertyPurchaseAmount = dwelling.PropertyPurchaseAmount,
                PurchaseDate = dwelling.PurchaseDate,
                NamesOnLease = dwelling.NamesOnLease,
                PhoneNumberForTennet = dwelling.PhoneNumberForTennet,
                PrimaryTennetEmailAddress = dwelling.PrimaryTennetEmailAddress,
                CurrentMonthlyRentAmountSignedForThisDwelling = dwelling.CurrentMonthlyRentAmountSignedForThisDwelling,
                LeaseRenewalDate = dwelling.LeaseRenewalDate,
                StateAbbreviation = "KY"
            };

            return View(viewModel);
        }

        // POST: Dwellings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, [Bind(Include = "Id,PropertyAddressNumber,Availability,CurrentlyRented,PropertyStreetName,PropertyCity,PropertyPostalCode,PropertyPurchaseAmount,PurchaseDate,NamesOnLease,PhoneNumberForTennet,PrimaryTennetEmailAddress,CurrentMonthlyRentAmountSignedForThisDwelling,LeaseRenewalDate,StateAbbreviation")] DwellingViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            if (ModelState.IsValid)
            {
                var dwelling = _db.Dwellings.Find(id);
                if (dwelling == null)
                {
                    return HttpNotFound();
                }

                dwelling.PropertyAddressNumber = viewModel.PropertyAddressNumber;
                dwelling.Availability = viewModel.Availability;
                dwelling.CurrentlyRented = viewModel.CurrentlyRented;
                dwelling.PropertyStreetName = viewModel.PropertyStreetName;
                dwelling.PropertyCity = viewModel.PropertyCity;
                dwelling.PropertyPostalCode = viewModel.PropertyPostalCode;
                dwelling.PropertyPurchaseAmount = viewModel.PropertyPurchaseAmount;
                dwelling.PurchaseDate = viewModel.PurchaseDate;
                dwelling.NamesOnLease = viewModel.NamesOnLease;
                dwelling.PhoneNumberForTennet = viewModel.PhoneNumberForTennet;
                dwelling.PrimaryTennetEmailAddress = viewModel.PrimaryTennetEmailAddress;
                dwelling.CurrentMonthlyRentAmountSignedForThisDwelling = viewModel.CurrentMonthlyRentAmountSignedForThisDwelling;
                dwelling.LeaseRenewalDate = viewModel.LeaseRenewalDate;

                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        // GET: Dwellings/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Dwelling dwelling = _db.Dwellings.Find(id);
            if (dwelling == null)
            {
                return HttpNotFound();
            }

            var viewModel = new DwellingViewModel
            {
                Id = dwelling.Id,
                PropertyAddressNumber = dwelling.PropertyAddressNumber,
                Availability = dwelling.Availability,
                CurrentlyRented = dwelling.CurrentlyRented,
                PropertyStreetName = dwelling.PropertyStreetName,
                PropertyCity = dwelling.PropertyCity,
                PropertyPostalCode = dwelling.PropertyPostalCode,
                PropertyPurchaseAmount = dwelling.PropertyPurchaseAmount,
                PurchaseDate = dwelling.PurchaseDate,
                NamesOnLease = dwelling.NamesOnLease,
                PhoneNumberForTennet = dwelling.PhoneNumberForTennet,
                PrimaryTennetEmailAddress = dwelling.PrimaryTennetEmailAddress,
                CurrentMonthlyRentAmountSignedForThisDwelling = dwelling.CurrentMonthlyRentAmountSignedForThisDwelling,
                LeaseRenewalDate = dwelling.LeaseRenewalDate,
                StateAbbreviation = "KY"
            };

            return View(viewModel);
        }

        // POST: Dwellings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Dwelling dwelling = _db.Dwellings.Find(id);
            if (dwelling == null)
            {
                return HttpNotFound();
            }

            _db.Dwellings.Remove(dwelling);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}