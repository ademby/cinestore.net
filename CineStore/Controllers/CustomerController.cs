using CineStore.Data;
using CineStore.Models;
using CineStore.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CineStore.Controllers;

public class CustomerController(ApplicationDbContext context, ICustomerService customerService) : Controller
{
    // GET: Customer
    public async Task<IActionResult> Index()
    {
        var applicationDbContext = context.Customers.Include(c => c.MembershipType);
        return View(await applicationDbContext.ToListAsync());
    }

    // GET: Customer/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await context.Customers
            .Include(c => c.MembershipType)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // GET: Customer/Create
    public IActionResult Create()
    {
        ViewData["MembershipType"] = new SelectList(
            context.MembershipTypes,
            "Id",
            "Name");
        return View();
    }

    // POST: Customer/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,MembershipTypeId,isSubscribed")] Customer customer)
    {
        if (ModelState.IsValid && !customer.Name.IsNullOrEmpty())
        {
            context.Add(customer);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Showing errors
        ViewBag.Errors = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();
        if (customer.Name.IsNullOrEmpty())
        {
            ViewBag.Errors.Add("Please enter a name.");
        }

        ViewData["MembershipType"] = new SelectList(
            context.MembershipTypes,
            "Id",
            "Name",
            customer.MembershipTypeId);
        return View(customer);
    }

    // GET: Customer/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }

        ViewData["MembershipType"] = new SelectList(context.MembershipTypes, "Id", "Name", customer.MembershipTypeId);
        return View(customer);
    }

    // POST: Customer/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,MembershipTypeId,isSubscribed")] Customer customer)
    {
        if (id != customer.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(customer);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(customer.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["MembershipType"] = new SelectList(context.MembershipTypes, "Id", "Name", customer.MembershipTypeId);
        return View(customer);
    }

    // GET: Customer/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await context.Customers
            .Include(c => c.MembershipType)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // POST: Customer/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer != null)
        {
            context.Customers.Remove(customer);
        }

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CustomerExists(int id)
    {
        return context.Customers.Any(e => e.Id == id);
    }

    public async Task<IActionResult> Activity4()
    {
        return View(await customerService.GetSubscribedCustomersWithDiscountOver10());
    }
}