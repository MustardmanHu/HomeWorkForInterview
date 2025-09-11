using HomeworkForInterview.Repository.Repository;
using HomeworkForInterview.Web.ViewModels;

namespace HomeworkForInterview.Web.Service.Service
{

    public interface IEmployeeService
    {
        Task<SearchEmployeeViewModel_result> SearchData(SearchEmployeeViewModel_param model);
    }
    public class EmployeeService(IEmployeeRepository employeeRepo) : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo = employeeRepo;

        public async Task<SearchEmployeeViewModel_result> SearchData(SearchEmployeeViewModel_param model)
        {
            //1.初始化結果物件並將查詢參數填入
            var result = new SearchEmployeeViewModel_result() { Data = [], Total = 0 };
            if (model == null)
            {
                return result;
            }
            //填入查詢參數
            result.City = string.IsNullOrEmpty(model.City) ? String.Empty : model.City.Trim();
            result.Country = string.IsNullOrEmpty(model.Country) ? String.Empty : model.Country.Trim();
            result.Name = string.IsNullOrEmpty(model.Name) ? String.Empty : model.Name.Trim();
            result.EmployeeID = model.EmployeeID == 0 ? 0 : model.EmployeeID;
            result.PageSize = model.PageSize == 0 ? 0 : model.PageSize;
            result.PageIndex = model.PageIndex == 0 ? 0 : model.PageIndex;

            //2.參數檢核，並為資料筆數加上預設值(第一頁10筆)
            if (model.PageIndex <= 0)
            {
                model.PageIndex = 1;
            }
            if (model.PageSize <= 0)
            {
                model.PageSize = 10;
            }

            //3.取得資料
            var datas = await _employeeRepo.SearchData(model.Name, model.EmployeeID, model.City, model.Country, model.PageIndex, model.PageSize);

            //4.計算資料筆數
            int total = await _employeeRepo.CountData(model.Name, model.EmployeeID, model.City, model.Country);

            //5.組合結果
            if (datas != null)
            {
                //如果查詢筆數大於總筆數則調整為總筆數，避免顯示異常
                if (result.PageSize > total)
                    result.PageSize = total;
                result.Data = datas;
                result.Total = total;
            }

            return result;
        }
    }
}
