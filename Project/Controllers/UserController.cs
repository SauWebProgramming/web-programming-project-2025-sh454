using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandTrade.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SecondHandTrade.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(string searchString, string roleFilter, int page = 1, int pageSize = 10)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["RoleFilter"] = roleFilter;

            var usersQuery = _userManager.Users.AsQueryable();

            // Arama filtresi
            if (!string.IsNullOrEmpty(searchString))
            {
                usersQuery = usersQuery.Where(u =>
                    u.FirstName.Contains(searchString) ||
                    u.LastName.Contains(searchString) ||
                    u.Email.Contains(searchString) ||
                    u.UserName.Contains(searchString));
            }

            // Rol filtresi
            if (!string.IsNullOrEmpty(roleFilter) && roleFilter != "Tümü")
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(roleFilter);
                var userIdsInRole = usersInRole.Select(u => u.Id);
                usersQuery = usersQuery.Where(u => userIdsInRole.Contains(u.Id));
            }

            var totalUsers = await usersQuery.CountAsync();
            var users = await usersQuery
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Kullanıcıların rollerini al
            var userRoles = new Dictionary<string, List<string>>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = roles.ToList();
            }

            ViewBag.UserRoles = userRoles;
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            // Sayfalama bilgisi
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);
            ViewBag.PageSize = pageSize;
            ViewBag.TotalUsers = totalUsers;

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleRole(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var isInRole = await _userManager.IsInRoleAsync(user, roleName);

            if (isInRole)
            {
                // Rolü kaldır
                var result = await _userManager.RemoveFromRoleAsync(user, roleName);
                if (result.Succeeded)
                {
                    TempData["Success"] = $"{user.FirstName} {user.LastName} kullanıcısından '{roleName}' rolü kaldırıldı.";
                }
                else
                {
                    TempData["Error"] = "Rol kaldırılırken hata oluştu.";
                }
            }
            else
            {
                // Rol ekle
                var result = await _userManager.AddToRoleAsync(user, roleName);
                if (result.Succeeded)
                {
                    TempData["Success"] = $"{user.FirstName} {user.LastName} kullanıcısına '{roleName}' rolü eklendi.";
                }
                else
                {
                    TempData["Error"] = "Rol eklenirken hata oluştu.";
                }
            }

            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            // Admin kendini silemez
            if (user.UserName == "admin@secondhand.com")
            {
                TempData["Error"] = "Ana admin kullanıcısı silinemez.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = $"{user.FirstName} {user.LastName} kullanıcısı başarıyla silindi.";
            }
            else
            {
                TempData["Error"] = "Kullanıcı silinirken hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string userId, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            // Mevcut şifreyi kaldır ve yenisini ayarla
            var removePasswordResult = await _userManager.RemovePasswordAsync(user);
            if (removePasswordResult.Succeeded)
            {
                var addPasswordResult = await _userManager.AddPasswordAsync(user, newPassword);
                if (addPasswordResult.Succeeded)
                {
                    TempData["Success"] = $"{user.FirstName} {user.LastName} kullanıcısının şifresi sıfırlandı.";
                }
                else
                {
                    TempData["Error"] = "Şifre sıfırlanırken hata oluştu.";
                }
            }
            else
            {
                TempData["Error"] = "Şifre sıfırlanırken hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UserDetails(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            ViewBag.UserRoles = userRoles;
            ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> ResetPasswordForm(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.UserName = $"{user.FirstName} {user.LastName}";
            ViewBag.UserId = userId;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPasswordForm(string userId, string newPassword, string confirmPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("confirmPassword", "Şifreler eşleşmiyor.");
            }

            if (ModelState.IsValid)
            {
                // Mevcut şifreyi kaldır ve yenisini ayarla
                var removePasswordResult = await _userManager.RemovePasswordAsync(user);
                if (removePasswordResult.Succeeded)
                {
                    var addPasswordResult = await _userManager.AddPasswordAsync(user, newPassword);
                    if (addPasswordResult.Succeeded)
                    {
                        TempData["Success"] = $"{user.FirstName} {user.LastName} kullanıcısının şifresi başarıyla sıfırlandı.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        foreach (var error in addPasswordResult.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Şifre sıfırlanırken hata oluştu.");
                }
            }

            ViewBag.UserName = $"{user.FirstName} {user.LastName}";
            ViewBag.UserId = userId;
            return View();
        }
    }
}