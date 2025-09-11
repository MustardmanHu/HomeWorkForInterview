using Microsoft.AspNetCore.Mvc;

namespace HomeworkForInterview.Web.Controllers
{
    public class EmployeeController : Controller
    {
        /// <summary>
        /// 搜尋列表
        /// </summary>
        /// <returns></returns>
        public IActionResult SearchList()
        {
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
