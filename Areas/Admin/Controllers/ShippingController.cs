using Microsoft.AspNetCore.Mvc;
using ProniaAdmin.Contexts;
using ProniaAdmin.Migrations;
using ProniaAdmin.Models;

namespace ProniaAdmin.Areas.Admin.Controllers;

[Area("Admin")]
public class ShippingController(AppDBContext _context) : Controller
{
    public IActionResult Index()
    {
        var shippings = _context.Shippings.ToList();
        return View(shippings);
    }


    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    public IActionResult Create(Shipping shippings)
    {
        if (!ModelState.IsValid) return View(shippings);
        _context.Shippings.Add(shippings);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var shipping = _context.Shippings.FirstOrDefault(s => s.Id == id);
        if (shipping == null) return NotFound();
        _context.Shippings.Remove(shipping);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Update(int id)
    {
        var shipping = _context.Shippings.FirstOrDefault(s => s.Id == id);
        if (shipping == null) return NotFound();
        return View(shipping);
    }

    [HttpPost]
    public IActionResult Update(Shipping shipping)
    {
        if (!ModelState.IsValid) return View();

        var existShipping = _context.Shippings.FirstOrDefault(s => s.Id == shipping.Id);
        if (existShipping == null) return NotFound();

        existShipping.Name = shipping.Name;
        existShipping.Description = shipping.Description;
        existShipping.ImageUrl = shipping.ImageUrl;

        _context.Shippings.Update(existShipping);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}
