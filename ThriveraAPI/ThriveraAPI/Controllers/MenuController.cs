using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ThriveraAPI.Common;
using ThriveraAPI.Models;

namespace ThriveraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly CommonCls _common;
        public MenuController(CommonCls common)
        {
            _common = common;
        }
        [Authorize]
        [HttpPost("menu")]
        public async Task<IActionResult> GetMenu()
        {
            using var connection = new SqlConnection(_common.GetConnection());

            // Load modules
            var modules = await connection.QueryAsync<dynamic>(
                "SELECT ModuleID, ModuleName, ModuleIcon FROM Login_Module WHERE IsActive=1 AND IsDeleted=0 ORDER BY ModulePriority");

            // Load menus
            var menus = await connection.QueryAsync<dynamic>(
                "SELECT MenuID, MenuName, ParentMenuID, MenuURL, MenuImage, ModuleID FROM Login_Menu WHERE IsActive=1 AND IsDeleted=0 ORDER BY Priority");

            // Build hierarchy
            var result = new List<Menu.MenuItem>();

            foreach (var module in modules)
            {
                var moduleItem = new Menu.MenuItem
                {
                    Name = module.ModuleName,
                    Icon = module.ModuleIcon,
                    Path = null,
                    Children = new List<Menu.MenuItem>()
                };

                // ✅ 1. Top-level menus (ParentMenuID is null)
                var topLevelMenus = menus.Where(m => m.ModuleID == module.ModuleID && m.ParentMenuID == null);

                foreach (var menu in topLevelMenus)
                {
                    var menuItem = new Menu.MenuItem
                    {
                        Name = menu.MenuName,
                        Icon = menu.MenuImage ?? "FaBook",
                        Path = menu.MenuURL,
                        Children = new List<Menu.MenuItem>()
                    };

                    // ✅ 2. Direct child menus (ParentMenuID == 0 → clickable only, no submenus)
                    var directChildren = menus.Where(c => c.ParentMenuID == 0 && c.ModuleID == module.ModuleID).ToList();
                    foreach (var child in directChildren)
                    {
                        menuItem.Children.Add(new Menu.MenuItem
                        {
                            Name = child.MenuName,
                            Icon = child.MenuImage ?? "FaBook",
                            Path = child.MenuURL,
                            Children = null // no further nesting
                        });
                    }

                    // ✅ 3. Normal submenus (ParentMenuID = some other MenuID)
                    var subMenus = menus.Where(c => c.ParentMenuID == menu.MenuID).ToList();
                    foreach (var sub in subMenus)
                    {
                        menuItem.Children.Add(new Menu.MenuItem
                        {
                            Name = sub.MenuName,
                            Icon = sub.MenuImage ?? "FaBook",
                            Path = sub.MenuURL,
                            Children = null
                        });
                    }

                    moduleItem.Children!.Add(menuItem);
                }

                result.Add(moduleItem);
            }

            return Ok(result);
        }
    }
}
