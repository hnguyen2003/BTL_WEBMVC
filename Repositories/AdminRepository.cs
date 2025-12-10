using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLiCafeSaaS.Data;
using QuanLiCafeSaaS.Models;

namespace QuanLiCafeSaaS.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<object> _hasher = new();

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Admin?> GetByUsernameAsync(string adminname)
        {
            return await _context.Admins.FirstOrDefaultAsync(a => a.Adminname == adminname);
        }

        public async Task AddAsync(Admin admin)
        {
            admin.PasswordHash = _hasher.HashPassword(null, admin.PasswordHash);
            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();
        }

        public Task<bool> VerifyPasswordAsync(Admin admin, string plainPassword)
        {
            var result = _hasher.VerifyHashedPassword(null, admin.PasswordHash, plainPassword);
            return Task.FromResult(result == PasswordVerificationResult.Success);
        }
    }
}
