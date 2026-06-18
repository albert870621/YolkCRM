using yolkCRM.Models.DTO;
using static yolkCRM.Models.DTO.CommonDTO;

namespace yolkCRM.IService
{
    public interface ICommonService
    {
        List<CountyDTO> GetAllCounty();
        List<TownshipDTO> GetTownList(string CountyId);
        List<BusinessTypeDTO> GetAllBussinessType();
        List<PaymentTypeDTO> GetAllPaymentType();
    }
}
