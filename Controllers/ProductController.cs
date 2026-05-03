using Microsoft.AspNetCore.Mvc;
using VanPhongPhamWeb.Models;

public class ProductController : Controller
{
    private readonly AppDbContext _context;
    public ProductController(AppDbContext context) => _context = context;

    public IActionResult Index() => View(_context.Products.ToList());

    [HttpGet] public IActionResult Create() => View();
    [HttpPost]
    public IActionResult Create(Product p)
    {
        if (ModelState.IsValid) { _context.Products.Add(p); _context.SaveChanges(); return RedirectToAction("Index"); }
        return View(p);
    }

    [HttpGet] public IActionResult Edit(int id) => View(_context.Products.Find(id));
    [HttpPost]
    public IActionResult Edit(Product p)
    {
        if (ModelState.IsValid) { _context.Products.Update(p); _context.SaveChanges(); return RedirectToAction("Index"); }
        return View(p);
    }

    public IActionResult Delete(int id)
    {
        var p = _context.Products.Find(id);
        if (p != null) { _context.Products.Remove(p); _context.SaveChanges(); }
        return RedirectToAction("Index");
    }
}