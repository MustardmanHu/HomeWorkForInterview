using HomeworkForInterview.Repository.Models;
using HomeworkForInterview.Repository.Repository;
using HomeworkForInterview.Web.ViewModels;

namespace HomeworkForInterview.Web.Service.Service
{

    public interface IEmployeeService
    {
        Task<bool> CreateEmployee(EmployeeModel model);
        Task<bool> DeleteEmployee(int employeeId);

        /// <summary>
        /// 透過ID取得員工資料
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        Task<EmployeeModel?> GetEmployeeById(int employeeId);
        /// <summary>
        /// 搜尋員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<SearchEmployeeViewModel_result> SearchData(SearchEmployeeViewModel_param model);
        /// <summary>
        /// 更新員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<bool> UpdateEmployee(EmployeeModel model);
    }
    public class EmployeeService(IEmployeeRepository employeeRepo) : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo = employeeRepo;

        /// <summary>
        /// 搜尋員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<SearchEmployeeViewModel_result> SearchData(SearchEmployeeViewModel_param model)
        {
            //1.初始化結果物件並將查詢參數填入
            var result = new SearchEmployeeViewModel_result() { Data = [], Total = 0 };
            if (model == null)
            {
                return result;
            }
            // 填入查詢參數到結果物件中
            // 使用三元運算子處理空字串，確保資料的一致性
            result.City = string.IsNullOrEmpty(model.City) ? String.Empty : model.City.Trim();
            result.Country = string.IsNullOrEmpty(model.Country) ? String.Empty : model.Country.Trim();
            result.Name = string.IsNullOrEmpty(model.Name) ? String.Empty : model.Name.Trim();
            result.EmployeeID = model.EmployeeID == 0 ? 0 : model.EmployeeID;
            result.PageSize = model.PageSize == 0 ? 0 : model.PageSize;
            result.PageIndex = model.PageIndex == 0 ? 0 : model.PageIndex;

            // 2. 參數檢核，並為資料筆數加上預設值(第一頁10筆)
            // 確保分頁參數的有效性，避免無效的查詢條件
            // TODO: 測試發現預設值設定邏輯可能有問題，需要檢查 result 物件的預設值設定
            if (model.PageIndex <= 0)
            {
                model.PageIndex = 1; // 設定為第一頁
            }
            if (model.PageSize <= 0)
            {
                model.PageSize = 10; // 設定預設每頁顯示 10 筆資料
            }

            // 3. 取得資料
            // 呼叫 Repository 層進行實際的資料庫查詢
            var datas = await _employeeRepo.SearchData(model.Name, model.EmployeeID, model.City, model.Country, model.PageIndex, model.PageSize);

            // 4. 計算資料筆數
            // 取得符合查詢條件的總筆數，用於分頁計算
            int total = await _employeeRepo.CountData(model.Name, model.EmployeeID, model.City, model.Country);

            // 5. 組合結果
            // 將查詢結果和分頁資訊組合到結果物件中
            if (datas != null)
            {
                // 如果查詢筆數大於總筆數則調整為總筆數，避免顯示異常
                // 這是一個安全機制，確保不會顯示超過實際資料量的頁面
                // TODO: 測試發現頁面大小調整邏輯可能有問題，需要檢查 result.PageSize 的設定時機
                if (result.PageSize > total)
                    result.PageSize = total;
                
                // 設定查詢結果和總筆數
                result.Data = datas;
                result.Total = total;
            }

            return result;
        }
        /// <summary>
        /// 透過ID取得員工資料
        /// </summary>
        /// <param name="employeeid">員工編號</param>
        /// <returns>員工資料物件，如果找不到則回傳 null</returns>
        public async Task<EmployeeModel?> GetEmployeeById(int employeeid)
        {
            // 驗證員工編號的有效性
            // 如果員工編號為 0，則直接回傳 null，避免無效的資料庫查詢
            if (employeeid == 0)
            {
                return null;
            }
            
            // 透過 Repository 層查詢員工資料
            // 使用可 null 型別 (EmployeeModel?) 來處理可能不存在的員工資料
            EmployeeModel? result = await _employeeRepo.GetEmpDataById(employeeid);
            
            // 回傳查詢結果（可能為 null）
            return result;
        }
        /// <summary>
        /// 更新員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateEmployee(EmployeeModel model)
        {
            //1.參數檢核
            if (model == null)
            {
                return false;
            }
            //2.更新員工資料
            return await _employeeRepo.UpdateEmpData(model);
        }
        /// <summary>
        /// 刪除員工資料
        /// </summary>
        /// <param name="employeeId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteEmployee(int employeeId)
        {
            return await _employeeRepo.DeleteEmpData(employeeId);
        }
        /// <summary>
        /// 新增員工資料
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> CreateEmployee(EmployeeModel model)
        {
            return await _employeeRepo.CreateEmpData(model);
        }
    }
}
