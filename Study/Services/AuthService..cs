using Microsoft.AspNetCore.Identity;
using Study.Data.Repositories;
using Study.Entities;

namespace Study.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(string name, string email, string password);
        Task<User?> LoginAsync(string email, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IPasswordHasher<User> _hasher;

        public AuthService(IUserRepository users, IPasswordHasher<User> hasher)
        {
            _users = users;
            _hasher = hasher;
        }

        public async Task<User?> RegisterAsync(string name, string email, string password)
        {
            if (await _users.GetByEmailAsync(email) is not null)
                return null; // email занят

            var user = new User { Name = name, Email = email };
            user.PasswordHash = _hasher.HashPassword(user, password);

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();
            return user;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            var user = await _users.GetByEmailAsync(email);
            if (user is null) return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Failed ? null : user;
        }
    }
}