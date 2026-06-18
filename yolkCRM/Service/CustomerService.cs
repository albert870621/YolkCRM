using yolkCRM.Helper;
using yolkCRM.IService;
using yolkCRM.Models.Context;
using yolkCRM.Models.DTO;
using yolkCRM.Models.POCO;
using yolkCRM.Service.Methods;

namespace yolkCRM.Service
{
    public class CustomerService(YolkTPEContext _db): ICustomerService
    {
        public List<CustomerDTO> GetAllCustomers()
        {
            var data = from c in _db.Customers
                       join ct in _db.Counties on c.FK_County equals ct.PkCounty
                       join t in _db.Townships on c.FK_Township equals t.PkTownship
                       join b in _db.BusinessTypes on c.BusinessType equals b.PkBussinessType
                       where !c.IsDelete
                       select new CustomerDTO
                       {
                           Id = c.PK_CustomerId,
                           BusinessType = b.Name,
                           Name = c.Name,
                           Address = c.Address,
                           Contactor = c.Contactor,
                           Phone = c.Phone,
                           TransactionDate = c.TransactionDate
                       };
            return data.ToList();
        }

        public List<CustomerDetail> GetCustomer(Guid id)
        {
            var data = from c in _db.Customers
                       join ct in _db.Counties on c.FK_County equals ct.PkCounty
                       join t in _db.Townships on c.FK_Township equals t.PkTownship
                       join b in _db.BusinessTypes on c.BusinessType equals b.PkBussinessType
                       where c.PK_CustomerId == id && !c.IsDelete
                       select new CustomerDetail
                       {
                           PkCustomerId = id,
                           Name = c.Name,
                           BusinessType = b.PkBussinessType,
                           County = ct.CountyId,
                           Township = t.TownshipId,
                           Address = c.Address,
                           Contactor = c.Contactor,
                           Phone = c.Phone,
                           PaymentType = c.PaymentType,
                           Price = c.Price,
                           Sales = c.Sales,
                           TransactionDate = c.TransactionDate,
                           Memo = c.Memo
                       };
            return data.ToList();
        }

        public string AddCustomer(CustomerDetail CustomerData)
        {
            var result = "";
            try
            {
                var County = _db.Counties.FirstOrDefault(a => a.CountyId == CustomerData.County);
                if (County == null)
                    return "新增失敗!縣市資料無效";

                var Township = _db.Townships.FirstOrDefault(a =>
                    a.TownshipId == CustomerData.Township && a.FkCounty == County.PkCounty);
                if (Township == null)
                    return "新增失敗!鄉鎮市區與縣市不相符";

                var newCustomer = new Customer
                {
                    PK_CustomerId = Guid.NewGuid(),
                    Name = CustomerData.Name,
                    BusinessType = CustomerData.BusinessType,
                    FK_County = County.PkCounty,
                    FK_Township = Township.PkTownship,
                    Address = CustomerData.Address,
                    Contactor = CustomerData.Contactor,
                    Phone = CustomerData.Phone,
                    TransactionDate = CustomerData.TransactionDate,
                    PaymentType = CustomerData.PaymentType,
                    Price = CustomerData.Price,
                    Sales = CustomerData.Sales,
                    Memo = CustomerData.Memo
                };
                _db.Customers.Add(newCustomer);
                _db.SaveChanges();
                return result = "新增成功!";
            }
            catch (Exception)
            {
                return result = "新增失敗，請稍後再試";
            }
        }
        public string UpdateCustomer(CustomerDetail CustomerData)
        {
            var result = "";
            try
            {
                var CustomerCheck = _db.Customers.Where(c => c.PK_CustomerId == CustomerData.PkCustomerId).FirstOrDefault();
                if (CustomerCheck == null)
                {
                    return result = "無此客戶資料，請確認!";
                }
                var CustomerDBData = _db.Customers.Where(c => c.PK_CustomerId == CustomerData.PkCustomerId).FirstOrDefault();
                var County = _db.Counties.Where(a => a.CountyId == CustomerData.County).Select(a => a.PkCounty).FirstOrDefault();
                var Township = _db.Townships.Where(a => a.TownshipId == CustomerData.Township && a.FkCounty == County).Select(a => a.PkTownship).FirstOrDefault();
                if (County == Guid.Empty || Township == Guid.Empty)
                    return "儲存失敗!鄉鎮市區與縣市資料無效";
                CustomerDBData.Name = CustomerData.Name;
                CustomerDBData.BusinessType = CustomerData.BusinessType;
                CustomerDBData.FK_County = County;
                CustomerDBData.FK_Township = Township;
                CustomerDBData.Address = CustomerData.Address;
                CustomerDBData.Contactor = CustomerData.Contactor;
                CustomerDBData.Phone = CustomerData.Phone;
                CustomerDBData.TransactionDate = CustomerData.TransactionDate;
                CustomerDBData.PaymentType = CustomerData.PaymentType;
                CustomerDBData.Price = CustomerData.Price;
                CustomerDBData.Sales = CustomerData.Sales;
                CustomerDBData.Memo = CustomerData.Memo;
                _db.Customers.Update(CustomerDBData);
                _db.SaveChanges();
                return result = "儲存成功!";
            }
            catch (Exception)
            {
                return result = "儲存失敗，請稍後再試";
            }
        }
        public bool DeleteCustomer(Guid id)
        {
            return DeleteCustomers(new[] { id }) == 1;
        }

        public int DeleteCustomers(IEnumerable<Guid> ids)
        {
            var idList = ids.Distinct().ToList();
            var customers = _db.Customers
                .Where(c => idList.Contains(c.PK_CustomerId) && !c.IsDelete)
                .ToList();

            foreach (var customer in customers)
                customer.IsDelete = true;

            _db.SaveChanges();
            return customers.Count;
        }
    }
}
