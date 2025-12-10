using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public int BusinessID { get; set; }

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User>> GetAllAsync(bool includeRole = false)
        {
            var query = _context.Users
                .Where(u => u.Admin.BusinessID == BusinessID);

            if (includeRole)
                query = query.Include(u => u.Role);

            return await query.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id, bool includeRole = false)
        {
            var query = _context.Users
                .Where(u => u.Admin.BusinessID == BusinessID);

            if (includeRole)
                query = query.Include(u => u.Role);

            return await query.FirstOrDefaultAsync(u => u.UserID == id);
        }

        public async Task AddAsync(User user)
        {
            // Kiểm tra BusinessID thông qua AdminID đã gán
            var admin = await _context.Admins.FindAsync(user.AdminID);
            
            if (admin == null)
                throw new InvalidOperationException("Admin không tồn tại.");
            
            if (admin.BusinessID != BusinessID)
                throw new UnauthorizedAccessException("Không thể thêm nhân viên thuộc doanh nghiệp khác.");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(User user)
        {
            var existing = await _context.Users
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(u => u.UserID == user.UserID);

            if (existing == null)
                throw new KeyNotFoundException("Không tìm thấy người dùng cần cập nhật.");

            if (existing.Admin.BusinessID != BusinessID)
                throw new UnauthorizedAccessException("Không có quyền chỉnh sửa nhân viên này.");

            // Gán toàn bộ giá trị từ user vào existing
            _context.Entry(existing).CurrentValues.SetValues(user);

            // Không cho phép EF ghi đè các trường nhạy cảm
            _context.Entry(existing).Property(u => u.AdminID).IsModified = false;
            _context.Entry(existing).Property(u => u.BusinessID).IsModified = false;

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(u => u.UserID == id && u.Admin.BusinessID == BusinessID);

            if (user == null)
                throw new UnauthorizedAccessException("Không có quyền xóa nhân viên này.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Users
                .AnyAsync(u => u.UserID == id && u.Admin.BusinessID == BusinessID);
        }
        public async Task<bool> CanDeleteAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null || user.Admin.BusinessID != BusinessID)
                return false;

            return !await _context.StockEntries.AnyAsync(s => s.UserID == id)
                && !await _context.Orders.AnyAsync(o => o.UserID == id)
                && !await _context.InventoryAdjustments.AnyAsync(i => i.UserID == id);
        }

        public async Task<bool> IsRoleInUseAsync(int roleId)
        {
            return await _context.Users
                .AnyAsync(u => u.RoleID == roleId && u.Admin.BusinessID == BusinessID);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> VerifyPasswordAsync(User user, string password)
        {
            // ⚠️ Ở sản phẩm thực tế bạn nên dùng hash (BCrypt, Argon2,...)
            return await Task.FromResult(user.PasswordHash == password);
        }
    }
}
