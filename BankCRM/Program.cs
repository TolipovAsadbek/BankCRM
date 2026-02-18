using BankCRM.Presentation;

namespace BankCRM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isExit = true;
            while (isExit)
            {
                Console.WriteLine("1.Foydalanuvchi qo'shish");
                Console.WriteLine("2.Foydalanuvchini yangilash");
                Console.WriteLine("3.Foydalanuvchini o'chirish");
                Console.WriteLine("4.Barcha foydalanuvchilarni chiqarish");
                Console.WriteLine("5.Id si kiritilgan foydalanuvchini chiqarish");
                Console.WriteLine("6.Dasturdan chiqish\n");
                Console.Write("Yuqoridagilardan birini tanlang: ");
                string choice = Console.ReadLine();
                Console.Clear();
                switch (choice)
                {
                    case "1":
                        UI.Add();
                        Console.WriteLine();
                        break;
                    case "2":
                        UI.Update();
                        Console.WriteLine();
                        break;
                    case "3":
                        UI.Delete();
                        Console.WriteLine();
                        break;
                    case "4":
                        UI.ReadAllUsers();
                        Console.WriteLine();
                        break;
                    case "5":
                        UI.Read();
                        Console.WriteLine();
                        break;
                    case "6":
                        isExit = false;
                        Console.WriteLine("Dastur tugadi");
                        break;
                    default:
                        Console.WriteLine("Noto'g'ri tanlov!!! Qaytadan urinib ko'ring");
                        break;

                }
            }
        }
    }
}
