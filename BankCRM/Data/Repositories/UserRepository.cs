using BankCRM.Data.IRepositories;
using BankCRM.Domain.Configurations;
using BankCRM.Domain.Entities;

namespace BankCRM.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        string path = DataBasePath.Path;
        public User Create(User user)
        {
            user.Id=GenerateId();
            string person = $"{user.Id} | {user.FirstName} | {user.LastName} | {user.Email} | {user.Password} | {user.CreatedAt}\n";
            File.AppendAllText(path, person);
            return user;
        }

        public bool Delete(long id)
        {
            var users = GetAll();
            bool isAvailable = false;
            File.WriteAllText(path, string.Empty);
            foreach (var user in users)
            {
                if (user.Id == id)
                {
                    isAvailable = true;
                    continue;
                }
                Create(user);
            }
            return isAvailable;
        }

        public IEnumerable<User> GetAll()
        {
            List<User> ls = new List<User>();
            string[] users = File.ReadAllLines(path);
            foreach (string user in users)
            {
                if(string.IsNullOrWhiteSpace(user))
                    continue;
                string[] parts = user.Split('|');

                User person = new User();
                person.Id = long.Parse(parts[0].Trim());
                person.FirstName = (parts[1].Trim());
                person.LastName = (parts[2].Trim());
                person.Email = (parts[3].Trim());
                person.Password = (parts[4].Trim());
                person.CreatedAt = DateTime.Parse(parts[5].Trim());
                ls.Add(person);
            }
            return ls;
        }

        public User GetById(long id)
        {
            var users = GetAll();
            var user = users.FirstOrDefault(x => x.Id == id);
            return user;
        }

        public User Update(User user)
        {
            var users = GetAll();
            File.WriteAllText(path, string.Empty);
            User modifiedUser = null;
            foreach (var person in users)
            {
                if (person.Id == user.Id)
                {
                    person.FirstName = user.FirstName;
                    person.LastName = user.LastName;
                    person.Email = user.Email;
                    person.Password = user.Password;
                    modifiedUser = person;
                }
                Create(person);
            }
            return modifiedUser;
        }
        private long GenerateId()
        {
            var users = GetAll();

            if (!users.Any())
                return 1;

            return users.Max(x => x.Id) + 1;
        }

    }
}
