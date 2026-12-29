namespace John_Baxter_Schilling.Data
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity;
    using System.Linq;

    public class Property : DbContext
    {
        // Your context has been configured to use a 'Property' connection string from your application's
        // configuration file (App.config or Web.config). By default, this connection string targets the
        // 'John_Baxter_Schilling.Data.Property' database on your LocalDb instance.
        //
        // If you wish to target a different database and/or database provider, modify the 'Property' 
        // connection string in the application configuration file.
        //
        // Note: Consider migrating to Entity Framework Core for better .NET 8 compatibility and 
        // improved performance features.
        public Property()
            : base("name=Property")
        {
        }

        // Add a DbSet for each entity type that you want to include in your model. For more information
        // on configuring and using a Code First model, see http://go.microsoft.com/fwlink/?LinkId=390109.

        public virtual DbSet<Dwelling> Dwellings { get; set; }

        /// <summary>
        /// Configures the model creating before saving.
        /// </summary>
        /// <param name="modelBuilder">The builder being used to construct the model.</param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Dwelling entity
            modelBuilder.Entity<Dwelling>()
                .Property(d => d.PropertyAddressNumber)
                .IsRequired();

            modelBuilder.Entity<Dwelling>()
                .Property(d => d.PropertyStreetName)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Dwelling>()
                .Property(d => d.PropertyCity)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Dwelling>()
                .Property(d => d.PropertyPostalCode)
                .IsRequired();

            // Configure the OfficialAddress computed property is read-only
            // (EF will ignore it for insert/update since it's not a mapped property)

            // Configure enum mapping
            modelBuilder.Entity<Dwelling>()
                .Property(d => d.Availability)
                .HasColumnType("bit");

            modelBuilder.Entity<Dwelling>()
                .Property(d => d.CurrentlyRented)
                .HasColumnType("bit");
        }
    }

    public class Dwelling
    {
        /// <summary>
        /// Unique identifier for the dwelling record.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Unit / address number portion of the property.
        /// </summary>
        [Display(Name = "Unit / Address Number")]
        [Required]
        public int PropertyAddressNumber { get; set; }

        /// <summary>
        /// Availability status of the property.
        /// </summary>
        [Display(Name = "Availability?")]
        public bool? Availability { get; set; }

        /// <summary>
        /// Whether the property is currently rented.
        /// </summary>
        [Display(Name = "Currently Rented?")]
        public bool? CurrentlyRented { get; set; }

        /// <summary>
        /// Street name portion of the property address.
        /// </summary>
        [Display(Name = "Street")]
        [Required]
        [MaxLength(200)]
        public string PropertyStreetName { get; set; }

        /// <summary>
        /// City portion of the property address.
        /// </summary>
        [Display(Name = "City")]
        [Required]
        [MaxLength(100)]
        public string PropertyCity { get; set; }

        /// <summary>
        /// Postal / zip code for the property.
        /// </summary>
        [Display(Name = "Zip Code")]
        [Required]
        public int PropertyPostalCode { get; set; }

        /// <summary>
        /// Purchase price of the property.
        /// </summary>
        [Display(Name = "Purchase Price")]
        public int? PropertyPurchaseAmount { get; set; }

        /// <summary>
        /// Date when the property was purchased.
        /// </summary>
        [Display(Name = "Date of Purchase")]
        [Required]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// Names of parties on the lease/agreement.
        /// </summary>
        [Display(Name = "Names of Lease")]
        [MaxLength(500)]
        public string NamesOnLease { get; set; }

        /// <summary>
        /// Tennet's phone number for contact.
        /// </summary>
        [Display(Name = "Tennet's Phone Number")]
        [MaxLength(50)]
        public string PhoneNumberForTennet { get; set; }

        /// <summary>
        /// Tennet's email address for contact.
        /// </summary>
        [Display(Name = "Tennet's Email")]
        [MaxLength(256)]
        [DataType(DataType.EmailAddress)]
        public string PrimaryTennetEmailAddress { get; set; }

        /// <summary>
        /// Current monthly rent amount signed for this dwelling.
        /// </summary>
        [Display(Name = "Cashflow Unit Amount per Cycle")]
        public short? CurrentMonthlyRentAmountSignedForThisDwelling { get; set; }

        /// <summary>
        /// Lease renewal date.
        /// </summary>
        [Display(Name = "Lease Renewal Date")]
        [DataType(DataType.Date)]
        public DateTime? LeaseRenewalDate { get; set; }

        /// <summary>
        /// State abbreviation (hardcoded to KY per business rules).
        /// </summary>
        [NotMapped]
        public string StateAbbreviation => "KY";

        /// <summary>
        /// Computed official full address.
        /// </summary>
        [Display(Name = "Address")]
        [MaxLength(300)]
        public string OfficialAddress => $"{PropertyAddressNumber} {PropertyStreetName} {PropertyCity} {StateAbbreviation} {PropertyPostalCode}";

        /// <summary>
        /// Enum representing state abbreviations (kept for reference).
        /// </summary>
        public enum StateAbbreviationEnum
        {
            KY = 0,
            IN = 1,
            AA = 2,
            AE = 3,
            AK = 4,
            AL = 5,
            AP = 6,
            AR = 7,
            AS = 8,
            AZ = 9,
            CA = 10,
            CO = 11,
            CT = 12,
            DC = 13,
            DE = 14,
            FL = 15,
            FM = 16,
            GA = 17,
            GU = 18,
            HI = 19,
            IA = 20,
            ID = 21,
            IL = 22,
            KS = 23,
            LA = 24,
            MA = 25,
            MD = 26,
            ME = 27,
            MH = 28,
            MI = 29,
            MN = 30,
            MO = 31,
            MP = 32,
            MS = 33,
            MT = 34,
            NC = 35,
            ND = 36,
            NE = 37,
            NH = 38,
            NJ = 39,
            NM = 40,
            NV = 41,
            NY = 42,
            OH = 43,
            OK = 44,
            OR = 45,
            PA = 46,
            PR = 47,
            PW = 48,
            RI = 49,
            SC = 50,
            SD = 51,
            TN = 52,
            TX = 53,
            UT = 54,
            VA = 55,
            VI = 56,
            VT = 57,
            WA = 58,
            WI = 59,
            WV = 60,
            WY = 61
        }
    }

    /// <summary>
    /// The complete allowlist of fields approved for anonymous property display.
    /// Add a field only after reviewing its public-disclosure implications.
    /// </summary>
    public class PublicPropertyListing
    {
        /// <summary>
        /// The formatted address string (public-safe, no tenant details).
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Current status of the property (e.g., "Available", "Rented").
        /// </summary>
        public string Status { get; set; }
    }
}