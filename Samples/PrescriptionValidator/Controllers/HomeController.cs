using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrescriptionValidator.Models;

namespace PrescriptionValidator.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View(new PrescriptionViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(PrescriptionViewModel prescription)
    {
        prescription.IsValidated = ModelState.IsValid;
        return View(prescription);
    }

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
