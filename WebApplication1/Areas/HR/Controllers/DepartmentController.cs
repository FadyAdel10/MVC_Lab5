using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Areas.HR.Controllers
{
    public class DepartmentController : Controller
    {
        
        public CompanyDbContext Context = new CompanyDbContext();
        // GET: DepartmentController
        public ActionResult Index()
        {
            return View(Context.Departments.ToList());
        }

        // GET: DepartmentController/Details/5
        public ActionResult Details(int id)
        {
            return View(Context.Departments.FirstOrDefault(d => d.DeptID == id));
        }

        // GET: DepartmentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DepartmentController/Create
        [HttpPost]
        public ActionResult Create(Department department)
        {
            if(department != null)
            {
                Context.Departments.Add(department);
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // GET: DepartmentController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(Context.Departments.FirstOrDefault(d => d.DeptID == id));
        }

        // POST: DepartmentController/Edit/5
        [HttpPost]
        public ActionResult Edit(Department department)
        {
            var requiredDepartment = Context.Departments.FirstOrDefault(d => d.DeptID == department.DeptID);
            if(requiredDepartment != null)
            {
                requiredDepartment.Name = department.Name;
                requiredDepartment.Description = department.Description;

                Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // GET: DepartmentController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(Context.Departments.FirstOrDefault(d => d.DeptID == id));
        }

        // POST: DepartmentController/Delete/5
        [HttpPost]
        public ActionResult Delete(Department department)
        {
            var requiredDepartment = Context.Departments.FirstOrDefault(d => d.DeptID == department.DeptID);
            if (requiredDepartment != null)
            {
                Context.Departments.Remove(requiredDepartment);
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(department);
        }
    }
}
