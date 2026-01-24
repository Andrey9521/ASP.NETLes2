using ASP.NETLes2.Models;
using Microsoft.AspNetCore.Mvc;
using ASP.NETLes2.ViewModels;

namespace ASP.NETLes2.Controller;

public class HomeController : Microsoft.AspNetCore.Mvc.Controller
{
    
    List<Person> people;
    List<Company> companies;
    List<Ticket> tickets;
    public HomeController()
    {
        Company microsoft = new Company(1, "Microsoft", "USA");
        Company google = new Company(2, "Google", "USA");
        Company jetbrains = new Company(3, "JetBrains", "Czech");
        companies = new List<Company> { microsoft, google, jetbrains };

        people = new List<Person>
        {
            new Person(1, "Bob", 20, google),
            new Person(2, "Tom", 25, google),
            new Person(3, "Sam", 18, microsoft),
            new Person(4, "Alice", 40, jetbrains),
            new Person(5, "Jorg", 30, microsoft),
            new Person(6, "Cen", 25, google),
            new Person(7, "MAri", 24, jetbrains),
        };
        tickets = new List<Ticket>
        {
            new Ticket(
                1,
                "Концерт Imagine Dragons",
                "Квиток на вечірній концерт у Києві",
                750,
                DateTime.Now,
                DateTime.Now.AddDays(30),
                "Available",
                true
            ),
            
            new Ticket(
                2,
                "Кіно: Dune Part II",
                "Прем’єра фільму у Multiplex",
                180,
                DateTime.Now,
                DateTime.Now.AddDays(7),
                "Available",
                true
            ),
            new Ticket(
                3,
                "Театр: Лісова пісня",
                "Класична постановка у Львівському театрі",
                320,
                DateTime.Now,
                DateTime.Now.AddMonths(1),
                "Available",
                true
            ),
            new Ticket(
                4,
                "Apple Workshop",
                "Навчальний семінар з технікою Apple",
                500,
                DateTime.Now,
                DateTime.Now.AddDays(14),
                "Available",
                true
            ),
            new Ticket(
                5,
                "Музей науки",
                "Вхідний квиток на інтерактивну виставку",
                100,
                DateTime.Now,
                DateTime.Now.AddDays(60),
                "Available",
                true
            )
        };
        
    }

    public IActionResult PageModel(int? companyId)
    {
        List<CompanyModel> compModels = companies.Select(c => new CompanyModel(c.Id, c.Name)).ToList();
        compModels.Insert(0, new CompanyModel(0, "All"));

        PageModelViewModel viewModel = new() {Companies = compModels, People = people};

        if (companyId != null && companyId > 0)
        {
            viewModel.People = people.Where(p => p.Work.Id == companyId);
        }
        return View(viewModel);

    }
    public IActionResult Index()
    {
        // ViewData["Message"] = "Hello PV413";
        // ViewBag.Title = "Home Page";
        // ViewBag.People = new List<string> { "Tom", "Bob", "Sam" };
        //
        return View();
    }

    public IActionResult About()
    {
        return View();
    }
    public IActionResult Products()
    {
        return View();
    }
    [HttpGet]
    public IActionResult Registr()
    {
        return View();
    }
    [HttpPost]
    public string Registr(string username, string password, int age, string comment, bool isgrant, string color)
    {
        return $"User name: {username} Pass: {password} Age: {age} Comment: {comment} Grant = {isgrant} " +
               $"Color: {color}";
    }
    
    [HttpGet]
    public IActionResult Tickets()
    {
        return View(tickets);
    }


}