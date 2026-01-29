using exercise_2_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace exercise_2_1.Controllers
{
    public class HelloWorldController : Controller
    {
        private static List<DogViewModel> dogs = new List<DogViewModel>()
        {
            new DogViewModel() { Name = "Buddy", Age = 3 },
            new DogViewModel() { Name = "Max", Age = 5 },
            new DogViewModel() { Name = "Bella", Age = 2 }
        };
        public IActionResult Index()
        {
            DogViewModel dog = new DogViewModel()
            { Age = 3, Name = "Buddy" };
            return View(dogs);
        }
        public IActionResult Create() 
        {
            var dog = new DogViewModel();
            return View(dog);
        }
        public IActionResult CreateDog(DogViewModel dog) 
        {
            dogs.Add(dog);
            return RedirectToAction(nameof(Index));
            //return View("Index"); 
        }
        public String Welcome()
        {
            return "Hello {name}, NumTimes is: {numTimes}";
        }
    }
}
