using HomeworkForInterview.Repository.Models;

namespace HomeworkForInterview.Web.ViewModels
{
    public class SearchEmployeeViewModel_param
    {
        public string Name { get; set; }
        public int EmployeeID { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
    public class SearchEmployeeViewModel_result : SearchEmployeeViewModel_param
    {
        public required IEnumerable<SearchEmployeeModel> Data { get; set; }
        public int Total { get; set; }
    }

}
