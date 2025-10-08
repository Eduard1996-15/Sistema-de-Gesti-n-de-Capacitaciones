using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrainingManager.Data;
using TrainingManager.Models;

namespace TrainingManager.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<UsuarioSistema> _userManager;
        private readonly SignInManager<UsuarioSistema> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<UsuarioSistema> userManager, SignInManager<UsuarioSistema> signInManager, ApplicationDbContext con)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = con;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Si el usuario ya está autenticado, redirigir al Home
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string PasswordHash)
        {
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(PasswordHash))
            {
                var result = await _signInManager.PasswordSignInAsync(email, PasswordHash, isPersistent: true, lockoutOnFailure: false);
                
                var user = await _userManager.FindByEmailAsync(email);
                if (user != null)
                {
                    // guardar en user identity 
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.NameIdentifier, user.Id),
                        new Claim(ClaimTypes.Name, user.UserName),
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    // Cerrar cualquier sesión anterior
                    await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
                    
                    // Iniciar nueva sesión
                    await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal, 
                        new AuthenticationProperties { 
                            IsPersistent = true,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                        });

                    // Redirección explícita para asegurar que el layout se actualice
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Correo o contraseña incorrecta");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Debe ingresar un correo y contraseña");
            }
            
            // Retornar a la vista con errores
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult Register()
        {
            // Si el usuario ya está autenticado, redirigir al Home
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email, string username, string PasswordHash)
        {
            if (ModelState.IsValid)
            {
                var user = new UsuarioSistema
                {
                    UserName = username,
                    Email = email,
                    FechaCreacion = DateTime.Now,
                    Estado = "Activo"
                };

                var result = await _userManager.CreateAsync(user, PasswordHash);

                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: true);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View();
        }
    }
}
