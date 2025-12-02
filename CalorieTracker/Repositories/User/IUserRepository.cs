using CalorieTracker.Models;

namespace CalorieTracker.Repositories;

public interface IUserRepository
{
    Task<User?> GetByLogin(string login);
    Task<User?> GetById(int id);
    Task<User?> CreateUser(string login, string password);
    Task<User?> ValidateUser(string login, string password);
    Task<User?> DeleteUser(string login, string password);
    Task<User?> ChangeLogin(string login, string password, int userId);
}