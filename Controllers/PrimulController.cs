using Microsoft.AspNetCore.Mvc;

namespace Ciciovan_Bogdan_Ionut_Lab1.Controllers
{
    public class PrimulController : Controller
    {
        public string Index()
        {
            return "Bun venit!";
        }

        public string GreetUser()
        {
            return "Salut, bune venit pe site-ul meu";
        }

        public string AfisareData(string luna,int ziua)
        {
            return $"Este {ziua} {luna} 2025";
        }
    }
}
