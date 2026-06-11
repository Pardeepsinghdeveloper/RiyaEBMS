using System.Collections.Generic;

namespace RiyaEBMS.DTO
{
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }

    public class CreateEntityRequestDto
    {
        public long OrganizationId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateEntityRequestDto
    {
        public long EntityId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EntityShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class EntityListDto
    {
        public long EntityId { get; set; }
        public string EntityCode { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class EntityDetailsDto
    {
        public long EntityId { get; set; }
        public string EntityCode { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class EntityPagedRequestDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SearchText { get; set; }
    }

    public class EntityPagedResponseDto<T>
    {
        public long TotalRecords { get; set; }
        public List<T> Items { get; set; } = new();
    }
}

