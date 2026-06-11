namespace RiyaEBMS.DTO
{
    public class ERP
    {
        public class ApiResponseDto<T>
        {
            public bool Success { get; set; }

            public string Message { get; set; }

            public T Data { get; set; }
        }
        public class PagedRequestDto
        {
            public int PageNumber { get; set; }

            public int PageSize { get; set; }

            public string SearchText { get; set; }

            public string SortColumn { get; set; }

            public string SortDirection { get; set; }
        }
        public class PagedResponseDto<T>
        {
            public long TotalRecords { get; set; }

            public List<T> Items { get; set; }
        }
        public class CreateOrganizationRequestDto
        {
            public long TenantId { get; set; }

            public string OrganizationName { get; set; }

            public string OrganizationShortName { get; set; }

            public string Description { get; set; }
        }
        public class UpdateOrganizationRequestDto
        {
            public long OrganizationId { get; set; }

            public string OrganizationName { get; set; }

            public string OrganizationShortName { get; set; }

            public string Description { get; set; }
        }
        public class OrganizationListDto
        {
            public long OrganizationId { get; set; }

            public string OrganizationCode { get; set; }

            public string OrganizationName { get; set; }

            public string Status { get; set; }
        }
        public class OrganizationDetailsDto
        {
            public long OrganizationId { get; set; }

            public string OrganizationCode { get; set; }

            public string OrganizationName { get; set; }

            public string OrganizationShortName { get; set; }

            public string Description { get; set; }

            public string Status { get; set; }

            public List<AddressDto> Addresses { get; set; }

            public List<ContactDto> Contacts { get; set; }
        }
        public class CreateEntityRequestDto
        {
            public long OrganizationId { get; set; }

            public string EntityName { get; set; }

            public string EntityShortName { get; set; }

            public string Description { get; set; }
        }
        public class UpdateEntityRequestDto
        {
            public long EntityId { get; set; }

            public string EntityName { get; set; }

            public string EntityShortName { get; set; }

            public string Description { get; set; }
        }
        public class EntityListDto
        {
            public long EntityId { get; set; }

            public string EntityCode { get; set; }

            public string EntityName { get; set; }

            public string Status { get; set; }
        }
        public class EntityDetailsDto
        {
            public long EntityId { get; set; }

            public string EntityCode { get; set; }

            public string EntityName { get; set; }

            public string EntityShortName { get; set; }

            public string Description { get; set; }

            public string Status { get; set; }

            public List<ContactDto> Contacts { get; set; }
        }
     public class CreateOfficeRequestDto
{
public long EntityId { get; set; }


public string OfficeName { get; set; } = string.Empty;

public string OfficeShortName { get; set; } = string.Empty;

public string? Description { get; set; }


}

public class UpdateOfficeRequestDto
{
public long OfficeId { get; set; }
public string OfficeName { get; set; } = string.Empty;

public string OfficeShortName { get; set; } = string.Empty;

public string? Description { get; set; }

}

public class OfficeListDto
{
public long OfficeId { get; set; }


public string OfficeCode { get; set; } = string.Empty;

public string OfficeName { get; set; } = string.Empty;

public int StatusId { get; set; }

public string Status { get; set; } = string.Empty;


}

public class OfficeDetailsDto
{
public long OfficeId { get; set; }


public long EntityId { get; set; }

public string OfficeCode { get; set; } = string.Empty;

public string OfficeName { get; set; } = string.Empty;

public string OfficeShortName { get; set; } = string.Empty;

public string? Description { get; set; }

public int StatusId { get; set; }

public string Status { get; set; } = string.Empty;

public List<AddressDto> Addresses { get; set; } = new();

public List<ContactDto> Contacts { get; set; } = new();


}
        public class AddressDto
        {
            public long AddressId { get; set; }

            public int AddressTypeId { get; set; }

            public string AddressType { get; set; }

            public string AddressLine1 { get; set; }

            public string AddressLine2 { get; set; }

            public long? CountryId { get; set; }

            public long? StateId { get; set; }

            public long? CityId { get; set; }

            public string PostalCode { get; set; }

            public bool IsPrimary { get; set; }
        }
        public class ContactDto
        {
            public long ContactId { get; set; }

            public int ContactTypeId { get; set; }

            public string ContactType { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public string EmailAddress { get; set; }

            public string MobileNumber { get; set; }

            public string Designation { get; set; }

            public bool IsPrimary { get; set; }
        }
        public class ApprovalRequestDto
        {
            public long RecordId { get; set; }

            public string Remarks { get; set; }
        }
        public class RejectRequestDto
        {
            public long RecordId { get; set; }

            public string Remarks { get; set; }
        }
        public class LoginRequestDto
        {
            public string UserName { get; set; }

            public string Password { get; set; }
        }
        public class LoginResponseDto
        {
            public string AccessToken { get; set; }

            public DateTime ExpiresOn { get; set; }

            public string UserName { get; set; }

            public string RoleName { get; set; }
        }
        public class UserDto
        {
            public long UserId { get; set; }

            public string UserName { get; set; }

            public string FullName { get; set; }

            public string EmailAddress { get; set; }

            public string RoleName { get; set; }

            public string Status { get; set; }
        }
        public class DashboardSummaryDto
        {
            public long TotalOrganizations { get; set; }

            public long TotalEntities { get; set; }

            public long TotalOffices { get; set; }

            public long TotalUsers { get; set; }

            public long PendingApprovals { get; set; }
        }
    }
}

