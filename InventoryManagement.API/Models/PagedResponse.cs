using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.Models
{
    /// <summary>
    /// Class for a normalized Paginated Response 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PagedResponse<T>
    {
        #region Properties
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        [MaxLength(40)]
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        #endregion
    }

}
