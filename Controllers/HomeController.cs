using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BookLibrary.Models;
using BookLibrary.Repositories;

namespace BookLibrary.Controllers;

public class HomeController : Controller
{
    ILibraryRepository libraryRepo;

    public HomeController(ILibraryRepository libraryRepo)
    {
        this.libraryRepo = libraryRepo;
    }

    // Default = [Route("home")] 
    public IActionResult Index()
    {
        var books = libraryRepo.GetBooks();
        return View(books);
    }

    [Route("library/addbook/{Book}")]
    public IActionResult AddUpdateBook(Book book)
    {
        var result = libraryRepo.UpsertBook(book);
        return Ok(result);
    }

    [Route("privacy")]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
