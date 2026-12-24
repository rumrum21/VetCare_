
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;
using VetCare_.ViewModels;

namespace VetCare_.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly VetCareDbContext _context;

        public UsersController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            VetCareDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        private void LoadRoles()
        {
            ViewBag.Roles = new List<string>
            {
                "Admin",
                "Veteriner",
                "HayvanSahibi"
            };
        }

        private async Task LoadOwners(UserManagementViewModel model)
        {
            model.Owners = await _context.Owners
                .Where(o => o.IdentityUserId == null)
                .Select(o => new SelectListItem
                {
                    Value = o.Id.ToString(),
                    Text = o.FullName
                })
                .ToListAsync();
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<UserManagementViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                userList.Add(new UserManagementViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName ?? "",
                    Email = user.Email ?? "",
                    Role = roles.FirstOrDefault() ?? "Rol yok"
                });
            }

            return View(userList);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            LoadRoles();

            var model = new UserManagementViewModel();
            await LoadOwners(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserManagementViewModel model)
        {
            LoadRoles();
            await LoadOwners(model);

            if (model.Role == "HayvanSahibi")
            {
                if (!model.OwnerId.HasValue)
                {
                    ModelState.AddModelError(
                        "OwnerId", "Bir hayvan sahibi seçmelisiniz.");
                }
                else
                {
                    var owner = await _context.Owners
                        .FirstOrDefaultAsync(o => o.Id == model.OwnerId.Value);

                    if (owner == null || owner.IdentityUserId != null)
                    {
                        ModelState.AddModelError(
                            "OwnerId",
                            "Seçilen hayvan sahibi bulunamadı veya başka bir hesaba bağlı.");
                    }
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("Password", "Şifre zorunludur.");
                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                ModelState.AddModelError("Role", "Geçersiz rol seçildi.");
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            if (model.Role == "HayvanSahibi" && model.OwnerId.HasValue)
            {
                var owner = await _context.Owners
                    .FirstOrDefaultAsync(o => o.Id == model.OwnerId.Value);

                if (owner != null && owner.IdentityUserId == null)
                {
                    owner.IdentityUserId = user.Id;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    await _userManager.RemoveFromRoleAsync(user, model.Role);
                    await _userManager.DeleteAsync(user);

                    ModelState.AddModelError(
                        "OwnerId",
                        "Hayvan sahibi başka bir hesaba bağlanmış. Lütfen tekrar seçin.");

                    await LoadOwners(model);
                    return View(model);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            LoadRoles();

            var model = new UserManagementViewModel
            {
                Id = user.Id,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                Role = roles.FirstOrDefault() ?? ""
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserManagementViewModel model)
        {
            LoadRoles();

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return NotFound();

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                ModelState.AddModelError("Role", "Geçersiz rol seçildi.");
                return View(model);
            }

            if (user.Id == _userManager.GetUserId(User) &&
                model.Role != "Admin")
            {
                ModelState.AddModelError(
                    "Role", "Kendi Admin rolünüzü değiştiremezsiniz.");

                return View(model);
            }

            user.UserName = model.UserName;
            user.Email = model.Email;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Any())
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);

            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            // Kullanıcıya bağlı hayvan sahibi kaydını bul.
            var owner = await _context.Owners
                .FirstOrDefaultAsync(o => o.IdentityUserId == user.Id);

            // Önce bağlantıyı kaldır.
            if (owner != null)
            {
                owner.IdentityUserId = null;
                await _context.SaveChangesAsync();
            }

            // Ardından kullanıcı hesabını sil.
            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                // Silme başarısız olursa bağlantıyı eski hâline getir.
                if (owner != null)
                {
                    owner.IdentityUserId = user.Id;
                    await _context.SaveChangesAsync();
                }

                TempData["Error"] = "Kullanıcı silinemedi.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Kullanıcı hesabı başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
