using yolkCRM.Models.DTO;

namespace yolkCRM.IService
{
    public interface ICustomerService
    {
        List<CustomerDTO> GetAllCustomers();
        List<CustomerDetail> GetCustomer(Guid id);
        string AddCustomer(CustomerDetail CustomerData);
        string UpdateCustomer(CustomerDetail CustomerData);
        bool DeleteCustomer(Guid id);
        int DeleteCustomers(IEnumerable<Guid> ids);
    }
}
