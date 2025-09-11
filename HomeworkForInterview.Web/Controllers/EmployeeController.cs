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
            model ??= new SearchEmployeeViewModel_param();

            // 設定預設值
            if (model.PageIndex <= 0) model.PageIndex = 1;
            if (model.PageSize <= 0) model.PageSize = 10;

            var result = await _employeeService.SearchData(model);

            // 判斷是否為 Ajax 請求
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SearchList", result);
            }

            return View(result);
        }
        /// <summary>
        /// 編輯
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Edit()
        {
            return View();
        }
        /// <summary>
        /// 刪除
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Delete()
        {
            return View();
        }
        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}

