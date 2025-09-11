using HomeworkForInterview.Repository.Models;

namespace HomeworkForInterview.Web.ViewModels
{
    /// <summary>
    /// 員工搜尋查詢參數模型
    /// 用於接收前端傳入的搜尋條件和分頁參數
    /// </summary>
    public class SearchEmployeeViewModel_param
    {
        /// <summary>
        /// 員工姓名搜尋條件
        /// 使用 string.Empty 作為預設值，避免 null 參考例外
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// 員工編號搜尋條件
        /// </summary>
        public int EmployeeID { get; set; }
        
        /// <summary>
        /// 城市搜尋條件
        /// 使用 string.Empty 作為預設值，避免 null 參考例外
        /// </summary>
        public string City { get; set; } = string.Empty;
        
        /// <summary>
        /// 國家搜尋條件
        /// 使用 string.Empty 作為預設值，避免 null 參考例外
        /// </summary>
        public string Country { get; set; } = string.Empty;
        
        /// <summary>
        /// 目前頁面索引（從 1 開始）
        /// </summary>
        public int PageIndex { get; set; }
        
        /// <summary>
        /// 每頁顯示的資料筆數
        /// </summary>
        public int PageSize { get; set; }
    }
    /// <summary>
    /// 員工搜尋結果模型
    /// 繼承自查詢參數模型，並包含查詢結果和分頁資訊
    /// </summary>
    public class SearchEmployeeViewModel_result : SearchEmployeeViewModel_param
    {
        /// <summary>
        /// 查詢結果的員工資料集合
        /// 使用 required 關鍵字確保此屬性必須被初始化
        /// </summary>
        public required IEnumerable<EmployeeModel> Data { get; set; }
        
        /// <summary>
        /// 符合查詢條件的總筆數
        /// 用於分頁計算和顯示總筆數資訊
        /// </summary>
        public int Total { get; set; }
    }

}
