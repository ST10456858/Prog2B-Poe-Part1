namespace ContractMonthlyClaimSystem.Models
{
    public class AcademicManager
    {
        public int ManagerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public ICollection<Claim> Claims { get; set; }
    }
}