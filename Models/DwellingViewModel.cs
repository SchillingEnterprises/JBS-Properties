using System;
using System.ComponentModel.DataAnnotations;

namespace John_Baxter_Schilling.Models
{
    /// <summary>
    /// View model for dwelling property display and editing.
    /// Separates UI concerns from the entity model.
    /// </summary>
    public class DwellingViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Unit / Address Number")]
        public int PropertyAddressNumber { get; set; }

        [Display(Name = "Availability")]
        public bool? Availability { get; set; }

        [Display(Name = "Currently Rented")]
        public bool? CurrentlyRented { get; set; }

        [Display(Name = "Street")]
        public string PropertyStreetName { get; set; }

        [Display(Name = "City")]
        public string PropertyCity { get; set; }

        [Display(Name = "Zip Code")]
        public int PropertyPostalCode { get; set; }

        [Display(Name = "Purchase Price")]
        public int? PropertyPurchaseAmount { get; set; }

        [Display(Name = "Date of Purchase")]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }

        [Display(Name = "Names on Lease")]
        public string NamesOnLease { get; set; }

        [Display(Name = "Tennet's Phone Number")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumberForTennet { get; set; }

        [Display(Name = "Tennet's Email")]
        [DataType(DataType.EmailAddress)]
        public string PrimaryTennetEmailAddress { get; set; }

        [Display(Name = "Monthly Rent")]
        public short? CurrentMonthlyRentAmountSignedForThisDwelling { get; set; }

        [Display(Name = "Lease Renewal Date")]
        [DataType(DataType.Date)]
        public DateTime? LeaseRenewalDate { get; set; }

        [Display(Name = "State")]
        public string StateAbbreviation { get; set; }

        /// <summary>
        /// Computed full official address.
        /// </summary>
        public string OfficialAddress => $"{PropertyAddressNumber} {PropertyStreetName} {PropertyCity} {StateAbbreviation} {PropertyPostalCode}";
    }
}