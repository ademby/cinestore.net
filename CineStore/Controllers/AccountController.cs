using CineStore.Data;
using CineStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineStore.Controllers;

public class AccountController(UserManager<ApplicationUser> userManager,
    ApplicationDbContext context) : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(userManager.Users.ToList());
    }
    public IActionResult MyCart()
    {
        var currentUserId = userManager.GetUserId(User);
        var cart = context.Carts.Include(c=>c.Movies).FirstOrDefault(c => c.UserId == currentUserId);
        return View(cart);
    }
    
    public IActionResult AddToMyCart(int id)
    {
        try
        {
            var currentUserId = userManager.GetUserId(User);
            var cart = context.Carts.Include(c => c.Movies).First(c => c.UserId == currentUserId);
            var movie = context.Movies.Find(id);
            if (movie != null)
            {
                cart.Movies?.Add(movie);
                context.Carts.Update(cart);
                context.SaveChanges();
                return View("AddToMyCartSuccess");
            }
        }
        catch
        {
        }
        return View("AddToMyCartFail");
    }
}