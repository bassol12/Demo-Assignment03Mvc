using Demo.BLL.Servies;
using Microsoft.AspNetCore.Mvc;
namespace PL.Controllers

{
    public class DepartmentController(IDepartmentServies _departmentServies): Controller
    {
        [HttpGet]
        public IActionResult Index() 
        {   
            var department = _departmentServies.GetAllDepartment();
           return View(department);
        }

    }
}
