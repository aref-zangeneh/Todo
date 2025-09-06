using BCrypt.Net;
using TodoApp.Data.Entities;
using TodoApp.Data.UnitOfWork;

namespace TodoApp.Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => 
                (u.Username == username || u.Email == username) && u.IsActive);

            if (user == null || !VerifyPassword(password, user.Password))
                return null;

            // Update last login
            user.LastLogin = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return user;
        }

        public async Task<User?> RegisterAsync(string fullName, string username, string email, string password)
        {
            // Check if user already exists
            var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(u => 
                u.Username == username || u.Email == email);

            if (existingUser != null)
                return null;

            var user = new User
            {
                FullName = fullName,
                Username = username,
                Email = email,
                Password = HashPassword(password),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Assign default "User" role
            var userRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (userRole != null)
            {
                var userRoleAssignment = new UserRole
                {
                    UserId = user.Id,
                    RoleId = userRole.Id,
                    AssignedAt = DateTime.UtcNow
                };
                await _unitOfWork.UserRoles.AddAsync(userRoleAssignment);
                await _unitOfWork.SaveChangesAsync();
            }

            return user;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null || !VerifyPassword(currentPassword, user.Password))
                return false;

            user.Password = HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _unitOfWork.Users.GetByIdAsync(userId);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _unitOfWork.Users.FirstOrDefaultAsync(u => 
                u.Username == username || u.Email == username);
        }

        public async Task<bool> IsUserInRoleAsync(int userId, string roleName)
        {
            var userRoles = await _unitOfWork.UserRoles.FindAsync(ur => ur.UserId == userId);
            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
            
            var roles = await _unitOfWork.Roles.FindAsync(r => 
                roleIds.Contains(r.Id) && r.Name == roleName && r.IsActive);

            return roles.Any();
        }

        public async Task<IEnumerable<string>> GetUserRolesAsync(int userId)
        {
            var userRoles = await _unitOfWork.UserRoles.FindAsync(ur => ur.UserId == userId);
            var roleIds = userRoles.Select(ur => ur.RoleId).ToList();
            
            var roles = await _unitOfWork.Roles.FindAsync(r => 
                roleIds.Contains(r.Id) && r.IsActive);

            return roles.Select(r => r.Name);
        }

        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt());
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
