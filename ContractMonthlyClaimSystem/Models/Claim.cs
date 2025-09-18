namespace ContractMonthlyClaimSystem.Models
{
    public class Claim
    {
        public int ClaimId { get; set; }
        public int LecturerId { get; set; }
        public double HoursWorked { get; set; }
        public double RatePerHour { get; set; }
        public double TotalAmount => HoursWorked * RatePerHour;
        public string Status { get; set; } = "Pending";

        public Lecturer Lecturer { get; set; }
        public ICollection<SupportingDocument> SupportingDocuments { get; set; }
        public AcademicManager AcademicManager { get; set; }
    }
}