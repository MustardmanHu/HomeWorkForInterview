using HomeworkForInterview.Repository.Models;
using HomeworkForInterview.Web.Service.Service;
using HomeworkForInterview.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HomeworkForInterview.Web.Controllers
{
    public class EmployeeController(IEmployeeService employeeService) : Controller
    {
        private readonly IEmployeeService _employeeService = employeeService;

        /// <summary>
        /// 搜尋列表 - GET 請求（初始載入）
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SearchList()
        {
            var model = new SearchEmployeeViewModel_param
            {
                PageIndex = 1,
                PageSize = 10
            };
            var result = await _employeeService.SearchData(model);
            return View(result);
        }

        /// <summary>
        /// 搜尋列表 - POST 請求（查詢）
        /// </summary>
        /// <param name="model">查詢參數</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SearchList(SearchEmployeeViewModel_param model)
        {
            // 使用 null 合併運算子確保 model 不為 null，避免後續處理時發生例外
            model ??= new SearchEmployeeViewModel_param();

            // 設定預設值：確保分頁參數的有效性
            // 如果頁面索引小於等於 0，則設定為第一頁
            if (model.PageIndex <= 0) model.PageIndex = 1;
            // 如果每頁筆數小於等於 0，則設定為預設的 10 筆
            if (model.PageSize <= 0) model.PageSize = 10;

            // 呼叫服務層進行資料搜尋
            var result = await _employeeService.SearchData(model);

            // 判斷是否為 Ajax 請求
            // 透過檢查 Request Headers 中的 X-Requested-With 來判斷是否為 AJAX 請求
            // TODO: 測試發現此處可能發生 NullReferenceException，需要檢查 Request.Headers 是否為 null
            // 如果是 AJAX 請求，則回傳部分視圖（用於動態更新頁面內容）
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SearchList", result);
            }

            // 如果不是 AJAX 請求，則回傳完整視圖（用於一般頁面載入）
            return View(result);
        }
        /// <summary>
        /// 明細與編輯頁面
        /// </summary>
        /// <param name="employeeId">員工編號</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> EditableDetail(int employeeId)
        {
            // 驗證員工編號的有效性
            // 如果員工編號為 0 或無效，則重導向到搜尋列表頁面
            if (employeeId == 0)
            {
                return RedirectToAction("SearchList");
            }
            
            // 透過服務層取得員工資料
            // 使用可 null 型別 (EmployeeModel?) 來處理可能不存在的員工資料
            EmployeeModel? model = await _employeeService.GetEmployeeById(employeeId);
            
            // 檢查是否成功取得員工資料
            // 如果員工不存在（model 為 null），則重導向到搜尋列表頁面
            if (model == null)
            {
                return RedirectToAction("SearchList");
            }
            
            // 將員工資料傳遞給編輯頁面視圖
            return View(model);
        }
        /// <summary>
        /// 編輯
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeModel model)
        {
            bool result = await _employeeService.UpdateEmployee(model);
            return Json(result);
        }
        /// <summary>
        /// 刪除
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Delete(int employeeId)
        {
            bool result = await _employeeService.DeleteEmployee(employeeId);
            return Json(result);
        }
        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeModel model)
        {
            bool result = await _employeeService.CreateEmployee(model);
            return Json(result);
        }
    }
}

