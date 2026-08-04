using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.Models
{
    public class PagedResponse<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        [MaxLength(40)]
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

}
