using HomeworkForInterview.Web.Service.Service;
using HomeworkForInterview.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace HomeworkForInterview.Web.Controllers
{
    public class EmployeeController(IEmployeeService employeeService) : Controller
    {
        private readonly IEmployeeService _employeeService = employeeService;

        /// <summary>
        /// 搜尋列表
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> SearchList(SearchEmployeeViewModel_param model)
        {
            if (model != null)
            {
                SearchEmployeeViewModel_result result = await _employeeService.SearchData(model);
                return View(result);
            }
            return View();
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
