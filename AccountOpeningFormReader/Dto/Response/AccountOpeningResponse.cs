using System.ComponentModel.DataAnnotations;

namespace AccountOpeningFormReader.Dto.Response
{
    public class AccountOpeningResponse
    {
        public bool IsDraft { get; set; }
        public string? RequestId { get; set; }
        public string? RetailCustomerId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? MiddleName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Bvn { get; set; }
        public string? Nin { get; set; }
      //  public string? RelationshipManager { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public string? MaritalStatus { get; set; }
        public string? MaidenName { get; set; }
        public string? Nationality { get; set; }
        public string? StateOfOrigin { get; set; }
        public string? LgaOfOrigin { get; set; }
        public bool IsDualCitizen { get; set; }
        public string? AdditionalCountry { get; set; }
        public string? StateOfResidence { get; set; }
        public string? CityOfResidence { get; set; }
        public string? ResidentialStreetAddress { get; set; }
        public string? TaxId { get; set; }
        public string? ResidentPermitNumber { get; set; }
        public DateTime? ResidentPermitIssueDate { get; set; }
        public DateTime? ResidentPermitExpiryDate { get; set; }
        public string? Religion { get; set; }
        public string? Region { get; set; }

        //Pep Information
        public bool IsPep { get; set; }
        public string? PepDetails { get; set; }

        //Employment Details 
        public string? EmploymentStatus { get; set; }
        public string? Occupation { get; set; }
        public string? ExpectedAnnualIncome { get; set; }
        public string? EmployerName { get; set; }
        public string? EmployerAddress { get; set; }

        //Next of Kin
        public string? NextOfKinTitle { get; set; }
        public string? NextOfKinFirstName { get; set; }
        public string? NextOfKinMiddleName { get; set; }
        public string? NextOfKinLastName { get; set; }
        public string? NextOfKinDateOfBirth { get; set; }
        public string? NextOfKinGender { get; set; }
        public string? NextOfKinRelationship { get; set; }
        public string? NextOfKinPhoneNumber { get; set; }
        public string? NextOfKinEmail { get; set; }

        //Mandate card
        public string? SignatoryType { get; set; }
        public string? MandateCard { get; set; }

        // Account Services 
        public string? DebitCardPreferences { get; set; }
        public string? TransactionAlertPreferences { get; set; }
        public string? TokenPreference { get; set; }

        //Account Requirements
        [Required]
        public string SchemeCode { get; set; }
        public string? Tier { get; set; }
        public string? Currency { get; set; }
        public bool IsVanity { get; set; }
        public string? VanityNumber { get; set; }
        [Required]
        public string ProductDescription { get; set; }
        public string? AccountType { get; set; } //Current or Savings
        public string GlsubheadCode { get; set; }

        //Guardian Requirements
        public string? GuardianFirstName { get; set; }
        public string? GuardianLastName { get; set; }
        public string? GuardianMiddleName { get; set; }
        public DateTime? GuardianDateOfBirth { get; set; }
        public string? GuardianPhoneNumber { get; set; }
        public string? GuardianGender { get; set; }

        public bool IsStaff { get; set; }
        public bool IsKid { get; set; }
        public string StaffId { get; set; }

    }
}
