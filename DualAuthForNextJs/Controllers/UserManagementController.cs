using AppIdentity.Data;
using AppIdentity.Dtos;
using AppIdentity.Entities;
using DotNetCoreIdentity.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppIdentity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController : ControllerBase
    {
        private readonly ApplicationStoreContext _context;

        public UserManagementController(
            ApplicationStoreContext context
        )
        {
            _context = context;
        }

        [HttpPost("AssignMenuToRole")]
        public async Task<IActionResult> AssignMenuToRole(AssignMenuToRoleDto assignDto)
        {
            if (assignDto == null || assignDto.MenuOptionIds.Count == 0) return BadRequest();

            var list = new List<UserMenuOptionRole>();

            foreach (int menuId in assignDto.MenuOptionIds)
            {
                list.Add(new UserMenuOptionRole
                {
                    AspNetRoleId = assignDto.RoleId,
                    MenuOptionId = menuId
                });
            }

            await _context.AddRangeAsync(list);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("GetMenusByRole")]
        public async Task<IActionResult> GetMenusByRole(int roleId)
        {
            var menuIds = await _context.Set<UserMenuOptionRole>()
                .Where(rm => rm.AspNetRoleId == roleId)
                .Select(rm => rm.MenuOptionId)
                .ToListAsync();

            var list = await _context.Set<Lookup>()
                .Where(m => menuIds.Contains(m.LookupId))
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost("CreateUserGroup")]
        public async Task<IActionResult> CreateUserGroup(UserGroupRequestDto ugDto)
        {
            var ug = new UserGroup
            {
                AspNetRoleId = ugDto.RoleId,
                UserGroupName = ugDto.UserGroupName
            };

            await _context.AddAsync(ug);
            await _context.SaveChangesAsync();

            return Ok("User group created successfully");
        }
    }
}
