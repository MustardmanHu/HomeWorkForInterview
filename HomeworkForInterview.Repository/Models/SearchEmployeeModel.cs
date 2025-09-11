namespace HomeworkForInterview.Repository.Models
{
    public class SearchEmployeeModel
    {
        #region 原生資料表欄位
        public int EmployeeId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Title { get; set; }
        public string TitleOfCourtesy { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? HireDate { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string HomePhone { get; set; }
        public string Extension { get; set; }
        public string Notes { get; set; }
        public int? ReportsTo { get; set; }
        #endregion
        #region 擴充欄位
        /// <summary>
        /// 全名
        /// </summary>
        public string FullName { get { return this.FirstName + " " + this.LastName; } }
        #endregion
    }
}
