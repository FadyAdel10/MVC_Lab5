using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Areas.HR.Controllers
{
    public class EmployeeController : Controller
    {
        public CompanyDbContext Context = new CompanyDbContext();
        // GET: EmployeeController
        public ActionResult Index()
        {
            ViewBag.DepartmentsSelectList = new SelectList(Context.Departments.ToList(), "DeptID", "Name");
            return View(Context.Employees.Include(e => e.Dept).ToList());
        }
        // POST: EmployeeController
        [HttpPost]
        public ActionResult Index(IFormCollection collection)
        {
            int id = int.Parse(collection["DeptID"]);
            ViewBag.DepartmentsSelectList = new SelectList(Context.Departments.ToList(), "DeptID", "Name",id);
            return View(Context.Employees.Include(e => e.Dept).Where(e => e.DeptID == id).ToList());
        }

        // GET: EmployeeController/Details/5
        public ActionResult Details(int id)
        {
            return View(Context.Employees.Include(e => e.Dept).FirstOrDefault(e => e.EmpID == id));
        }

        // GET: EmployeeController/Create
        public ActionResult Create()
        {
            ViewBag.Departments = Context.Departments.ToList();
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        public ActionResult Create(Employee employee)
        {
            if (employee != null)
            {
                Context.Employees.Add(employee);
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Departments = Context.Departments.ToList();
            return View(employee);
        }

        // GET: EmployeeController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.Departments = Context.Departments.ToList();
            return View(Context.Employees.Include(e => e.Dept).FirstOrDefault(e => e.EmpID == id));
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        public ActionResult Edit(Employee employee)
        {
            var requiredEmployee = Context.Employees.FirstOrDefault(e => e.EmpID == employee.EmpID);
            if(requiredEmployee != null)
            {
                requiredEmployee.Name = employee.Name;
                requiredEmployee.Password = employee.Password;
                requiredEmployee.Salary = employee.Salary;
                requiredEmployee.JoinDate = employee.JoinDate;
                requiredEmployee.Email = employee.Email;
                requiredEmployee.PhoneNum = employee.PhoneNum;
                requiredEmployee.DeptID = employee.DeptID;

                Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // GET: EmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(Context.Employees.Include(e => e.Dept).FirstOrDefault(e => e.EmpID == id));
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        public ActionResult Delete(Employee employee)
        {
            var requiredEmployee = Context.Employees.FirstOrDefault(d => d.EmpID == employee.EmpID);
            if (requiredEmployee != null)
            {
                Context.Employees.Remove(requiredEmployee);
                Context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }
    }
}
