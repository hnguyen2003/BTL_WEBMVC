using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public int BusinessID { get; set; }

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _context.Roles
                .Where(r => r.BusinessID == BusinessID)
                .ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleID == id && r.BusinessID == BusinessID);
        }

        public async Task AddAsync(Role role)
        {
            role.BusinessID = BusinessID;
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Role role)
        {
            var existing = await _context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.RoleID == role.RoleID);

            if (existing == null || existing.BusinessID != BusinessID)
                throw new UnauthorizedAccessException("Không có quyền chỉnh sửa vai trò này.");

            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleID == id && r.BusinessID == BusinessID);

            if (role != null)
            {
                _context.Roles.Remove(role);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new UnauthorizedAccessException("Không có quyền xóa vai trò này.");
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Roles.AnyAsync(r => r.RoleID == id && r.BusinessID == BusinessID);
        }
    }
}
