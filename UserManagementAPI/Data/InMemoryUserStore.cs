using System;
using System.Collections.Generic;
using System.Linq;
using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public class InMemoryUserStore
    {
        private readonly List<User> _users = new List<User>();
        private int _nextId = 1;

        public InMemoryUserStore()
        {
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            _users.AddRange(new List<User>
            {
                new User
                {
                    Id = _nextId++,
                    FirstName = "John",
                    LastName = "Smith",
                    Email = "john.smith@techhive.com",
                    Department = "IT Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-6),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Sarah",
                    LastName = "Johnson",
                    Email = "sarah.johnson@techhive.com",
                    Department = "HR Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-8),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Michael",
                    LastName = "Davis",
                    Email = "michael.davis@techhive.com",
                    Department = "Finance Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-4),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Emily",
                    LastName = "Wilson",
                    Email = "emily.wilson@techhive.com",
                    Department = "Marketing Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-3),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "David",
                    LastName = "Brown",
                    Email = "david.brown@techhive.com",
                    Department = "Operations Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-10),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Lisa",
                    LastName = "Anderson",
                    Email = "lisa.anderson@techhive.com",
                    Department = "IT Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-2),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "James",
                    LastName = "Taylor",
                    Email = "james.taylor@techhive.com",
                    Department = "Finance Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-5),
                    IsActive = false
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Jennifer",
                    LastName = "Martinez",
                    Email = "jennifer.martinez@techhive.com",
                    Department = "HR Department",
                    CreatedDate = DateTime.UtcNow.AddMonths(-7),
                    IsActive = true
                }
            });
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _users.ToList();
        }

        public User GetUserById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public User CreateUser(User user)
        {
            user.Id = _nextId++;
            user.CreatedDate = DateTime.UtcNow;
            _users.Add(user);
            return user;
        }

        public User UpdateUser(int id, User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                user.FirstName = updatedUser.FirstName;
                user.LastName = updatedUser.LastName;
                user.Email = updatedUser.Email;
                user.Department = updatedUser.Department;
                user.IsActive = updatedUser.IsActive;
            }
            return user;
        }

        public bool DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _users.Remove(user);
                return true;
            }
            return false;
        }

        public bool IsEmailDuplicate(string email, int? excludeUserId = null)
        {
            return _users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) 
                && (excludeUserId == null || u.Id != excludeUserId));
        }
    }
}