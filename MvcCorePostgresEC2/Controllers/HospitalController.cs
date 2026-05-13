using Microsoft.AspNetCore.Mvc;
using MvcCorePostgresEC2.Models;
using MvcCorePostgresEC2.Repositories;
using System.Threading.Tasks;

namespace MvcCorePostgresEC2.Controllers
{
    public class HospitalController : Controller
    {

        private readonly DepartamentoRepository repository;

        public HospitalController(DepartamentoRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {

            List<Departamento> departamentos = await this.repository.GetDepartamentosAsync();
            return View(departamentos);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {

            Departamento departamento= await this.repository.GetDepartamentoAsync(id);

            return View(departamento);
        }
      
        public async Task<IActionResult> Create()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Departamento departamento)
        { 
               await this.repository.createDepartamentoAsync(departamento);
               return RedirectToAction("Index");
        }


    }
}
