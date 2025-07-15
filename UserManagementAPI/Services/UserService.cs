using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly InMemoryUserStore _userStore;

        public UserService(InMemoryUserStore userStore)
        {
            _userStore = userStore;
        }

        public Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var users = _userStore.GetAllUsers();
            return Task.FromResult(users);
        }

        public Task<User> GetUserByIdAsync(int id)
        {
            var user = _userStore.GetUserById(id);
            return Task.FromResult(user);
        }

        public Task<User> CreateUserAsync(User user)
        {
            if (_userStore.IsEmailDuplicate(user.Email))
            {
                throw new InvalidOperationException($"User with email {user.Email} already exists");
            }

            var createdUser = _userStore.CreateUser(user);
            return Task.FromResult(createdUser);
        }

        public Task<User> UpdateUserAsync(int id, User user)
        {
            var existingUser = _userStore.GetUserById(id);
            if (existingUser == null)
            {
                return Task.FromResult<User>(null);
            }

            if (_userStore.IsEmailDuplicate(user.Email, id))
            {
                throw new InvalidOperationException($"User with email {user.Email} already exists");
            }

            var updatedUser = _userStore.UpdateUser(id, user);
            return Task.FromResult(updatedUser);
        }

        public Task<bool> DeleteUserAsync(int id)
        {
            var result = _userStore.DeleteUser(id);
            return Task.FromResult(result);
        }

        public Task<bool> IsEmailDuplicateAsync(string email, int? excludeUserId = null)
        {
            var isDuplicate = _userStore.IsEmailDuplicate(email, excludeUserId);
            return Task.FromResult(isDuplicate);
        }
    }
}