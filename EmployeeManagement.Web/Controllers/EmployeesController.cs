using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagement.Web.Data;
using EmployeeManagement.Web.Models;

namespace EmployeeManagement.Web.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var list = await _context.Employees.OrderBy(e => e.EmployeeId).ToListAsync();
            return View(list);
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            var employee = new Employee
            {
                IsActive = true  // ensures checkbox shows checked
            };
            return View(employee);
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,FirstName,LastName,Email,Phone,Department,DateOfJoining,IsActive")] Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);

            try
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Employee created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                if (IsUniqueConstraintViolation(ex))
                    ModelState.AddModelError("Email", "That email is already in use.");
                else
                    ModelState.AddModelError("", "Unable to save changes. Try again.");
            }

            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmployeeId,FirstName,LastName,Email,Phone,Department,DateOfJoining,IsActive")] Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();
            if (!ModelState.IsValid) return View(employee);

            try
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Employee updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeeExists(employee.EmployeeId)) return NotFound();
                ModelState.AddModelError("", "Concurrency error while saving. Try again.");
            }
            catch (DbUpdateException ex)
            {
                if (IsUniqueConstraintViolation(ex))
                    ModelState.AddModelError("Email", "That email is already in use.");
                else
                    ModelState.AddModelError("", "Unable to save changes. Try again.");
            }

            return View(employee);
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: Employees/Delete/5 (Soft delete toggles IsActive=false)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            employee.IsActive = false;
            _context.Update(employee);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Employee deactivated (soft delete).";
            return RedirectToAction(nameof(Index));
        }

        // Optional: restore endpoint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            employee.IsActive = true;
            _context.Update(employee);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Employee reactivated.";
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id) => _context.Employees.Any(e => e.EmployeeId == id);

        private static bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            // SQL Server unique index violation error numbers typically 2601 or 2627
            if (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx)
            {
                return sqlEx.Number == 2627 || sqlEx.Number == 2601;
            }
            return false;
        }
    }
}
