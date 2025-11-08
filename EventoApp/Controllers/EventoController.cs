using Microsoft.AspNetCore.Mvc;
using EventoApp.Models;

namespace EventoApp.Controllers
{
    public class EventoController : Controller
    {
        // GET: /Evento/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Evento/Salvar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Salvar(EventoViewModel info)
        {
            if (!ModelState.IsValid)
            {
                // Retorna o formulário com as validações de cliente/servidor
                return View("Create", info);
            }

            // Aplicar regra de negócio
            if (info.NumeroParticipantes > 100)
            {
                ViewData["Mensagem"] = "Evento de grande porte";
            }
            else
            {
                ViewData["Mensagem"] = "Evento cadastrado com sucesso";
            }

            // Devolve explicitamente o ViewModel tratado via Model
            return View("Resultado", info);
        }
    }
}
