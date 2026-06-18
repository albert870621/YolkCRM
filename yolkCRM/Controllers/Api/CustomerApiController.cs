using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;
using yolkCRM.IService;
using yolkCRM.Models;
using yolkCRM.Models.DTO;

namespace yolkCRM.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerApiController : ControllerBase
    {
        private static readonly HashSet<string> SortFields =
            new(StringComparer.OrdinalIgnoreCase) { "Name", "BusinessType", "TransactionDate", "Contactor" };

        private readonly ICustomerService _customerService;
        private readonly ICommonService _commonService;

        public CustomerApiController(ICustomerService customerService, ICommonService commonService)
        {
            _customerService = customerService;
            _commonService = commonService;
        }

        [HttpGet("GetAllCustomers")]
        public ActionResult<CustomerListResponse> GetList(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? sortField = "TransactionDate",
            [FromQuery] string sortDirection = "desc",
            [FromQuery] string? keyword = null,
            [FromQuery] string? startDate = null,
            [FromQuery] string? endDate = null)
        {
            if (page < 1 || pageSize is < 1 or > 100)
                return ValidationError("page 必須大於 0，pageSize 必須介於 1 到 100。");
            if (!string.IsNullOrEmpty(sortField) && !SortFields.Contains(sortField))
                return ValidationError("sortField 不在允許清單中。");
            if (!string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase))
                return ValidationError("sortDirection 僅允許 asc 或 desc。");
            if (keyword?.Length > 100)
                return ValidationError("keyword 最多 100 字。");
            if (!TryParseDate(startDate, out var start) || !TryParseDate(endDate, out var end))
                return ValidationError("日期格式必須為 yyyy-MM-dd。");
            if (start.HasValue && end.HasValue && end < start)
                return ValidationError("endDate 不得早於 startDate。");

            var userRole = GetUserRole();
            var allData = _customerService.GetAllCustomers();
            var normalizedKeyword = keyword?.Trim();

            if (!string.IsNullOrEmpty(normalizedKeyword))
            {
                allData = allData.Where(c =>
                    c.Name.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase) ||
                    c.Contactor.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase) ||
                    c.Phone.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase) ||
                    c.Address.Contains(normalizedKeyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (start.HasValue)
                allData = allData.Where(c => c.TransactionDate >= start.Value).ToList();
            if (end.HasValue)
                allData = allData.Where(c => c.TransactionDate <= end.Value).ToList();

            var ascending = string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase);
            allData = sortField switch
            {
                "Name" => ascending ? allData.OrderBy(c => c.Name).ToList() : allData.OrderByDescending(c => c.Name).ToList(),
                "BusinessType" => ascending ? allData.OrderBy(c => c.BusinessType).ToList() : allData.OrderByDescending(c => c.BusinessType).ToList(),
                "Contactor" => ascending ? allData.OrderBy(c => c.Contactor).ToList() : allData.OrderByDescending(c => c.Contactor).ToList(),
                _ => ascending ? allData.OrderBy(c => c.TransactionDate).ToList() : allData.OrderByDescending(c => c.TransactionDate).ToList()
            };

            var totalCount = allData.Count;
            var pagedData = allData.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var columns = new List<TableColumn>
            {
                new() { Header = "店家名稱", Field = "Name", Sortable = true },
                new() { Header = "產業類型", Field = "BusinessType", Sortable = true },
                new() { Header = "地址", Field = "Address", Sortable = false },
                new() { Header = "聯絡人", Field = "Contactor", Sortable = true },
                new() { Header = "電話", Field = "Phone", Sortable = false },
                new() { Header = "建檔時間", Field = "TransactionDate", Sortable = true }
            };

            return Ok(new CustomerListResponse
            {
                Columns = columns,
                Rows = pagedData.Select(c => new Dictionary<string, string>
                {
                    ["Id"] = c.Id.ToString(),
                    ["Name"] = c.Name,
                    ["BusinessType"] = c.BusinessType,
                    ["Address"] = c.Address,
                    ["Contactor"] = c.Contactor,
                    ["Phone"] = c.Phone,
                    ["TransactionDate"] = c.TransactionDate.ToString("yyyy-MM-dd")
                }).ToList(),
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                SortField = sortField,
                SortDirection = sortDirection.ToLowerInvariant(),
                UserRole = userRole
            });
        }

        [HttpGet("GetCustomer/{id:guid}")]
        public ActionResult<PopupFormResponse> GetDetail(Guid id)
        {
            var isReadOnly = GetUserRole() == UserRoles.Viewer;
            var customer = _customerService.GetCustomer(id).FirstOrDefault();
            if (customer == null)
                return NotFound(new { success = false, message = "找不到該客戶資料" });

            return Ok(new PopupFormResponse
            {
                Success = true,
                Fields = BuildFields(customer, isReadOnly),
                IsReadOnly = isReadOnly
            });
        }

        [HttpGet("NewForm")]
        public ActionResult<PopupFormResponse> GetNewForm()
        {
            if (!UserRoles.CanCreate(GetUserRole()))
                return Forbid();

            var customer = new CustomerDetail
            {
                TransactionDate = DateOnly.FromDateTime(DateTime.Now)
            };
            return Ok(new PopupFormResponse
            {
                Success = true,
                Fields = BuildFields(customer, false),
                IsReadOnly = false
            });
        }

        [HttpPost("SaveCustomer")]
        public ActionResult Save([FromBody] CustomerDetail dto)
        {
            var validationMessage = ValidateCustomer(dto);
            if (validationMessage != null)
                return ValidationError(validationMessage);

            var userRole = GetUserRole();
            var isUpdate = dto.PkCustomerId.HasValue && dto.PkCustomerId != Guid.Empty;
            if (isUpdate && !UserRoles.CanEdit(userRole))
                return Forbid();
            if (!isUpdate && !UserRoles.CanCreate(userRole))
                return Forbid();

            var result = isUpdate
                ? _customerService.UpdateCustomer(dto)
                : _customerService.AddCustomer(dto);

            if (result.Contains("無效") || result.Contains("不相符"))
                return ValidationError(result);
            if (result.Contains("無此客戶"))
                return NotFound(new { success = false, message = result });
            if (result.Contains("失敗"))
                return StatusCode(500, new { success = false, message = "作業失敗，請稍後再試" });

            return Ok(new { success = true, message = result });
        }

        [HttpDelete("DeleteCustomer/{id:guid}")]
        public ActionResult Delete(Guid id)
        {
            if (!UserRoles.CanDelete(GetUserRole()))
                return Forbid();
            if (!_customerService.DeleteCustomer(id))
                return NotFound(new { success = false, message = "找不到該客戶資料" });

            return Ok(new { success = true, message = "刪除成功!" });
        }

        [HttpPost("DeleteCustomers")]
        public ActionResult DeleteMany([FromBody] DeleteCustomersRequest request)
        {
            if (!UserRoles.CanDelete(GetUserRole()))
                return Forbid();
            if (request.Ids.Count == 0)
                return ValidationError("請至少選擇一筆資料。");
            if (request.Ids.Count > 100)
                return ValidationError("單次最多刪除 100 筆資料。");

            var deletedCount = _customerService.DeleteCustomers(request.Ids);
            if (deletedCount == 0)
                return NotFound(new { success = false, message = "找不到可刪除的客戶資料" });

            return Ok(new { success = true, message = $"已刪除 {deletedCount} 筆資料", deletedCount });
        }

        private List<DynamicFieldViewModel> BuildFields(CustomerDetail customer, bool isReadOnly)
        {
            var businessTypes = _commonService.GetAllBussinessType();
            var counties = _commonService.GetAllCounty();
            var townships = string.IsNullOrEmpty(customer.County)
                ? new List<CommonDTO.TownshipDTO>()
                : _commonService.GetTownList(customer.County);
            var paymentTypes = _commonService.GetAllPaymentType();

            return new List<DynamicFieldViewModel>
            {
                Field("Name", "1. 店家名稱", "text", customer.Name, true, 50, isReadOnly),
                SelectField("BusinessType", "2. 產業類型", customer.BusinessType.ToString(), businessTypes.Select(x => Option(x.BusinessTypeId.ToString(), x.Name)), isReadOnly),
                SelectField("County", "3. 縣市", customer.County, counties.Select(x => Option(x.CountyId, x.Name)), isReadOnly),
                SelectField("Township", "4. 鄉鎮市區", customer.Township, townships.Select(x => Option(x.TownshipId, x.Name)), isReadOnly),
                Field("Address", "5. 地址", "text", customer.Address, true, 50, isReadOnly),
                Field("Contactor", "6. 聯絡人", "text", customer.Contactor, true, 10, isReadOnly),
                Field("Phone", "7. 電話", "text", customer.Phone, true, 15, isReadOnly),
                Field("TransactionDate", "8. 進件日期", "date", customer.TransactionDate.ToString("yyyy-MM-dd"), true, null, isReadOnly),
                SelectField("PaymentType", "9. 付款方式", customer.PaymentType.ToString(), paymentTypes.Select(x => Option(x.PaymentTypeId.ToString(), x.Name)), isReadOnly),
                Field("Price", "10. 價格", "number", customer.Price.ToString(), true, null, isReadOnly),
                Field("Sales", "11. 業務", "text", customer.Sales, true, 10, isReadOnly),
                Field("Memo", "12. 備註", "textarea", customer.Memo, false, 500, isReadOnly)
            };
        }

        private static DynamicFieldViewModel Field(
            string name, string label, string type, string? value, bool required, int? maxLength, bool isReadOnly)
        {
            return new DynamicFieldViewModel
            {
                Name = name,
                Label = label,
                Type = isReadOnly ? "readonly" : type,
                Value = value,
                Required = required,
                MaxLength = maxLength
            };
        }

        private static DynamicFieldViewModel SelectField(
            string name, string label, string value, IEnumerable<DynamicFieldOption> options, bool isReadOnly)
        {
            var optionList = options.ToList();
            var displayValue = isReadOnly
                ? optionList.FirstOrDefault(x => x.Value == value)?.Text ?? value
                : value;

            return new DynamicFieldViewModel
            {
                Name = name,
                Label = label,
                Type = isReadOnly ? "readonly" : "select",
                Value = displayValue,
                Options = optionList,
                Required = true
            };
        }

        private static DynamicFieldOption Option(string value, string text)
        {
            return new DynamicFieldOption { Value = value, Text = text };
        }

        private string GetUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? UserRoles.Viewer;
        }

        private static string? ValidateCustomer(CustomerDetail dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length > 50)
                return "店家名稱為必填且最多 50 字。";
            if (dto.BusinessType <= 0 || dto.PaymentType <= 0)
                return "產業類型與付款方式為必填。";
            if (string.IsNullOrWhiteSpace(dto.County) || string.IsNullOrWhiteSpace(dto.Township))
                return "縣市與鄉鎮市區為必填。";
            if (string.IsNullOrWhiteSpace(dto.Address) || dto.Address.Length > 50)
                return "地址為必填且最多 50 字。";
            if (string.IsNullOrWhiteSpace(dto.Contactor) || dto.Contactor.Length > 10)
                return "聯絡人為必填且最多 10 字。";
            if (string.IsNullOrWhiteSpace(dto.Phone) || dto.Phone.Length > 15)
                return "電話為必填且最多 15 字。";
            if (dto.Price < 0)
                return "價格不得小於 0。";
            if (string.IsNullOrWhiteSpace(dto.Sales) || dto.Sales.Length > 10)
                return "業務為必填且最多 10 字。";
            if (dto.Memo?.Length > 500)
                return "備註最多 500 字。";
            return null;
        }

        private static bool TryParseDate(string? value, out DateOnly? date)
        {
            date = null;
            if (string.IsNullOrWhiteSpace(value))
                return true;
            if (!DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                return false;

            date = parsed;
            return true;
        }

        private BadRequestObjectResult ValidationError(string message)
        {
            return BadRequest(new { success = false, errorCode = "VALIDATION_ERROR", message });
        }
    }

    public class DeleteCustomersRequest
    {
        public List<Guid> Ids { get; set; } = new();
    }

    public class CustomerListResponse
    {
        public List<TableColumn> Columns { get; set; } = new();
        public List<Dictionary<string, string>> Rows { get; set; } = new();
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public string? SortField { get; set; }
        public string SortDirection { get; set; } = "asc";
        public string UserRole { get; set; } = UserRoles.Viewer;
    }

    public class PopupFormResponse
    {
        public bool Success { get; set; }
        public List<DynamicFieldViewModel> Fields { get; set; } = new();
        public bool IsReadOnly { get; set; }
    }
}
