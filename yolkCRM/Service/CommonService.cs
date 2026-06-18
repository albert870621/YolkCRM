using yolkCRM.IService;
using yolkCRM.Models.Context;
using yolkCRM.Models.DTO;
using static yolkCRM.Models.DTO.CommonDTO;

namespace yolkCRM.Service
{
    public class CommonService (YolkTPEContext _db) : ICommonService
    {
        public List<CountyDTO> GetAllCounty()
        {
            var list = _db.Counties.Select(c => new CommonDTO.CountyDTO
            {
                CountyId = c.CountyId,
                Name = c.CountyName
            }).ToList();
            return list;
        }
        public List<TownshipDTO> GetTownList(string CountyId)
        {
            var County = _db.Counties.Where(c => c.CountyId == CountyId).FirstOrDefault();
            if (County == null)
                return new List<TownshipDTO>();

            var list = _db.Townships.Where(t => t.FkCounty == County.PkCounty).Select(t => new CommonDTO.TownshipDTO
            {
                TownshipId = t.TownshipId,
                Name = t.TownName,
                FkCounty = t.FkCounty
            }).ToList();
            return list;
        }
        public List<BusinessTypeDTO> GetAllBussinessType()
        {
            var list = _db.BusinessTypes.Select(b => new CommonDTO.BusinessTypeDTO
            {
                BusinessTypeId = b.PkBussinessType,
                Name = b.Name
            }).ToList();
            return list;
        }
        public List<PaymentTypeDTO> GetAllPaymentType()
        {
            var list = _db.PaymentTypes.Select(p => new CommonDTO.PaymentTypeDTO
            {
                PaymentTypeId = p.PkPaymentType,
                Name = p.Name
            }).ToList();
            return list;
        }
    }
}
