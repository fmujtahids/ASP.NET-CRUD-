using System.Runtime.InteropServices.JavaScript;
using BasiCrudApp.Data;
using Microsoft.AspNetCore.Mvc;
using BasiCrudApp.Models;
using BasiCrudApp.Models.ViewModels;

namespace BasiCrudApp.Controllers;

public class CrudController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public CrudController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    // GET
    public IActionResult Index()
    {
        var items = _context.Crud.ToList();
        var cvm = new CrudViewModel()
        {
            CrudList = items,
            CrudItem = new CRUDModel()
        };
        
        return View(cvm);
    }

    public IActionResult filtersearch(string searchInput)
    {
        ViewData["SearchResult"] = searchInput;
        var result = _context.Crud.Where(x => x.Name.ToLower().Contains(searchInput.ToLower())).ToList();
        return View(result);
    }

    [HttpPost]
    public IActionResult Upsert(CrudViewModel crud)
    {
        var item = _context.Crud.Find(crud.CrudItem.Id);
        if (item == null || item.Id == 0)
        {
            _context.Crud.Add(crud.CrudItem);
        }
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult GetTodo(int id)
    {
        var todo = _context.Crud.FirstOrDefault(x => x.Id == id);
        if (todo == null) return NotFound();
        
        return Json(new
        {
            id = todo.Id,
            name = todo.Name,
            category = todo.Category,
            description = todo.Description
        });
    }

    [HttpGet]
    public IActionResult editTodo(int todoId)
    {
        var result = _context.Crud.Where(x => x.Id == todoId).FirstOrDefault();
        if (result == null) return NotFound();
       
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult editTodo(CRUDModel crud)
    {
        var item = _context.Crud.FirstOrDefault(x => x.Id == crud.Id);
        if (item != null)
        {
            item.Name = crud.Name;
            item.Description = crud.Description;
            item.Category = crud.Category;
        }
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    
    
    public IActionResult DeleteItem(int todoId)
    {
        var item = _context.Crud.FirstOrDefault(x => x.Id == todoId);
        if (item == null) return NotFound();
        _context.Crud.Remove(item);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    
}