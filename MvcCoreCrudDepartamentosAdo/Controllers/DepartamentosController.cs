using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;
using System.Threading.Tasks;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        RepositoryDepartamentos repo;
        public DepartamentosController() {
            this.repo = new RepositoryDepartamentos();
        }

        public async Task<IActionResult> Index()
        {
            List<Departamento> departamentos = await this.repo.GetDepartamentosAsync();
            return View(departamentos);
        }
        public async Task<IActionResult> Details(int id)
        {
            Departamento departamento = await this.repo.FindDepartamentoAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }
        public async Task<IActionResult> NewDepartamento()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> NewDepartamento(int deptNo, string nombre, string localidad)
        {
            Departamento departamento = new Departamento()
            {
                DeptNo = deptNo,
                Nombre = nombre,
                Localidad = localidad
            };
            int registro = await this.repo.CreateDepartamentoAsync(departamento);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> UpdateDepartamento(int id)
        {
            Departamento departamento = await this.repo.FindDepartamentoAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }
            return View(departamento);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateDepartamento(int deptNo, string nombre, string localidad)
        {
            Departamento departamento = new Departamento()
            {
                DeptNo = deptNo,
                Nombre = nombre,
                Localidad = localidad
            };
            int registro = await this.repo.UpdateDepartamentoAsync(departamento);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            await this.repo.DeleteDepartamentoAsync(id);
            return RedirectToAction("Index");
        }
    }
}
