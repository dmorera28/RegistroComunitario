using Microsoft.AspNetCore.Mvc;
using RegistroComunitario.Models;

namespace RegistroComunitario.Controllers
{
    public class ParticipanteController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var participantes = RepositorioParticipantes.ObtenerParticipantes();
            return View(participantes);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Participante participante)
        {
            if (ModelState.IsValid)
            {
                RepositorioParticipantes.AgregarParticipante(participante);
                return RedirectToAction("Index");
            }
            return View(participante);
        }
    }
}
