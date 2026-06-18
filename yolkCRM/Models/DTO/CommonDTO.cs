namespace yolkCRM.Models.DTO
{
    public class CommonDTO
    {
        public class CountyDTO
        {
            public string CountyId { get; set; }
            public string Name { get; set; } = null!;
        }
        public class TownshipDTO
        {
            public string TownshipId { get; set; }
            public string Name { get; set; } = null!;
            public Guid FkCounty { get; set; }
        }
        public class BusinessTypeDTO
        {
            public int BusinessTypeId { get; set; }
            public string Name { get; set; } = null!;
        }
        public class PaymentTypeDTO
        {
            public int PaymentTypeId { get; set; }
            public string Name { get; set; } = null!;
        }
    }
}
