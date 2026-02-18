using BankCRM.Domain.Entities;

namespace BankCRM.Data.IRepositories
{
    public interface IUserRepository
    {
        public User Create(User user);
        public User Update(User user);
        public bool Delete(long id);
        public User GetById(long id);
        public IEnumerable<User> GetAll();

    }
}
