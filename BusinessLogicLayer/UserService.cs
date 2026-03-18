using System;
using System.Collections.Generic;
using System.Text;
using Core;
using DataAccessLayer;
using Entities;
using Core.Exceptions;

namespace BusinessLogicLayer
{
    public class UserService
    {
        private UserRepository Repository;
        public UserService()
        {
            Repository = new UserRepository();
        }
        public void Register(string username, string password)
        {
            ValidateUser(username, password);

            User NewUser = new User
            {
                ID = Guid.NewGuid(),
                Username = username,
                PasswordHash = SecurityHelper.HashPassword(password)
            };

            Repository.Add(NewUser);
        }

        public User Login(string username, string password)
        {
            ValidateUser(username, password);
            return Repository.Login(username, SecurityHelper.HashPassword(password));
        }

        private void ValidateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ValidationException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                throw new ValidationException("Password must be at least 8 characters.");
        }
    }
}
