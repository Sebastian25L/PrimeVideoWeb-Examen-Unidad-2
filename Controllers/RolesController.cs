using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideoWeb.Models;
using PrimeVideoWeb.Security;

namespace PrimeVideoWeb.Controllers;

[Authorize(Roles = "Administrador")]
public class RolesController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public RolesController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var modelo = new List<UsuarioRolesViewModel>();
        foreach (var u in usuarios)
        {
            modelo.Add(new UsuarioRolesViewModel
            {
                Id = u.Id,
                Email = u.Email ?? u.UserName ?? "",
                Roles = (await _userManager.GetRolesAsync(u)).ToList()
            });
        }
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Asignar(string userId, string rol)
    {
        if (!IdentitySeed.Roles.Contains(rol)) return BadRequest("Rol no permitido");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (user.Id == _userManager.GetUserId(User) && rol != "Administrador")
        {
            TempData["Error"] = "No puede quitarse a sí mismo el rol Administrador.";
            return RedirectToAction(nameof(Index));
        }

        var actuales = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, actuales);
        await _userManager.AddToRoleAsync(user, rol);

        TempData["Mensaje"] = $"Rol {rol} asignado a {user.Email}.";
        return RedirectToAction(nameof(Index));
    }
}