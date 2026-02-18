using BankCRM.Data.IRepositories;
using BankCRM.Data.Repositories;
using BankCRM.Domain.Configurations;
using BankCRM.Domain.Entities;
using System;

namespace BankCRM.Presentation
{
    public class UI
    {
        static IUserRepository userRepository = new UserRepository();
        public static void Add()
        {
            Console.Write("Ismingizni kiriting: ");
            string name = Console.ReadLine();
            Console.Write("Familyangizni kiriting: ");
            string surname = Console.ReadLine();
            Console.Write("Email kiriting: ");
            string email = Console.ReadLine();
            Console.Write("Password kiriting: ");
            string password = Console.ReadLine();
            userRepository.Create(new User
            {
                FirstName = name,
                LastName = surname,
                Email = email,
                Password = password,
                CreatedAt = DateTime.Now
            });
            Console.WriteLine("\nUser added.");
        }

        public static void Update()
        {
            Console.Write("Yangilanadigan Id kiriting: ");
            long id=long.Parse(Console.ReadLine());
            var existing=userRepository.GetById(id);
            if (existing == null)
            {
                Console.WriteLine("\nBunday Id ga ega foydalanuvchi topilmadi.");
            }
            else
            {
                Console.Write("Yangi ism kiriting: ");
                string name = Console.ReadLine();
                Console.Write("Yangi familiya kiriting: ");
                string sname = Console.ReadLine();
                Console.Write("Yangi email kiriting: ");
                string email = Console.ReadLine();
                Console.Write("Yangi password kiriting: ");
                string password = Console.ReadLine();
                User updated = new User()
                {
                    Id = id,
                    FirstName = name,
                    LastName = sname,
                    Email = email,
                    Password = password,
                    CreatedAt = DateTime.Now
                };
                userRepository.Update(updated);
                Console.WriteLine("\nUser updated");
            }
        }

        public static void Delete()
        {
            Console.Write("Id ni kiriting: ");
            long id = long.Parse(Console.ReadLine());
            var existing = userRepository.GetById(id);
            if (existing == null)
            {
                Console.WriteLine("\nBunday Id ga ega foydalanuvchi topilmadi.");
            }
            else
            {
                userRepository.Delete(id);
                Console.WriteLine("\nUser deleted.");
            }
        }

        public static void ReadAllUsers()
        {
            var users=userRepository.GetAll();
            if (new FileInfo(DataBasePath.Path).Length==0)
            {
                Console.WriteLine("Bironta ham foydalanuvchi mavjud emas");
            }
            else
            {
                foreach (var user in users)
                {
                    Console.WriteLine(user.FirstName);
                    Console.WriteLine(user.LastName);
                    Console.WriteLine(user.Email);
                    Console.WriteLine(user.CreatedAt);
                    Console.WriteLine();
                }
            }
        }
        public static void Read()
        {
            Console.Write("Foydalanuvchi idsini kiriting: ");
            long Id = long.Parse(Console.ReadLine());
            var person = userRepository.GetById(Id);
            if (person == null)
            {
                Console.WriteLine("\nBunday Id ga ega foydalanuvchi topilmadi.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine(person.FirstName);
                Console.WriteLine(person.LastName);
                Console.WriteLine(person.Email);
                Console.WriteLine(person.CreatedAt);
            }
        }

    }
}
