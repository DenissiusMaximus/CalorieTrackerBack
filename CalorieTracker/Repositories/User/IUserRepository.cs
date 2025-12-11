using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IUserRepository
{
    Task<User?> GetByLogin(string login);
    Task<User?> GetById(int id);
    Task<User?> CreateUser(string login, string password);
    Task<User?> ValidateUser(string login, string password);
    Task<bool?> DeleteUser(int userId);
    Task<User?> ChangeLogin(string login, int userId);
}