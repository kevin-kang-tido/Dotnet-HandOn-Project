using KangUMS.Core;
using KangUMS.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace KangUMS.Web.Controllers;

public class CustomerController(AppDbContext db) : Controller
{
    // GET: /Customer  (list)
    public async Task<IActionResult> Index()
    {
        var customers = await db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(customers);
    }

    // GET: /Customer/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var customer = await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return customer is null ? NotFound() : View(customer);
    }

    // GET: /Customer/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Customer/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Email,Phone")] Customer customer)
    {
        if (!ModelState.IsValid) return View(customer);

        if (await EmailTakenAsync(customer.Email, excludeId: null))
        {
            ModelState.AddModelError(nameof(Customer.Email), DuplicateEmailMessage);
            return View(customer);
        }

        db.Customers.Add(customer);
        if (!await TrySaveAsync())
        {
            ModelState.AddModelError(nameof(Customer.Email), DuplicateEmailMessage);
            return View(customer);
        }

        TempData["Message"] = $"Customer \"{customer.Name}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Customer/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : View(customer);
    }

    // POST: /Customer/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    // [FromRoute] stops the form field "Id" from overriding the URL id during model binding.
    public async Task<IActionResult> Edit([FromRoute] int id, [Bind("Id,Name,Email,Phone")] Customer customer)
    {
        if (id != customer.Id) return BadRequest();
        if (!ModelState.IsValid) return View(customer);

        var existing = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (existing is null) return NotFound();

        if (await EmailTakenAsync(customer.Email, excludeId: id))
        {
            ModelState.AddModelError(nameof(Customer.Email), DuplicateEmailMessage);
            return View(customer);
        }

        existing.Name = customer.Name;
        existing.Email = customer.Email;
        existing.Phone = customer.Phone;

        if (!await TrySaveAsync())
        {
            ModelState.AddModelError(nameof(Customer.Email), DuplicateEmailMessage);
            return View(customer);
        }

        TempData["Message"] = $"Customer \"{existing.Name}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Customer/Delete/5  (confirmation page)
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return customer is null ? NotFound() : View(customer);
    }

    // POST: /Customer/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return NotFound();

        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        TempData["Message"] = $"Customer \"{customer.Name}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private const string DuplicateEmailMessage = "This email is already used by another customer.";

    private Task<bool> EmailTakenAsync(string email, int? excludeId)
    {
        return db.Customers.AnyAsync(c => c.Email == email && (excludeId == null || c.Id != excludeId));
    }

    // Returns false only when MySQL rejects the save with a duplicate-key error (1062) on the
    // unique Email index. The duplicate check above handles the normal case; this covers two
    // requests passing that check at the same time. Any other failure is rethrown.
    private async Task<bool> TrySaveAsync()
    {
        try
        {
            await db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: 1062 })
        {
            return false;
        }
    }
}
