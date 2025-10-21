using ConsoleApp3;

namespace UserAppProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            user[] users = new user[3];

            for (int i = 0; i < users.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] İstifadəçi məlumatlarını daxil edin:");

                Console.Write("Fullname: ");
                string fullname = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                string password;
                while (true)
                {
                    Console.Write("Password: ");
                    password = Console.ReadLine();

                    user tempUser = new user(fullname, email, "Default123"); // Keçici obyekt

                    if (tempUser.PasswordChecker(password))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Xəta: Şifrə şərtlərə uyğun deyil. Yenidən cəhd edin!");
                    }
                }

                users[i] = new user(fullname, email, password);
                Console.WriteLine("İstifadəçi əlavə olundu!\n");
            }

          
            int choice;
            do
            {
                Console.WriteLine("\n--- MENYU ---");
                Console.WriteLine("1. Show all users");
                Console.WriteLine("2. Get info by ID");
                Console.WriteLine("0. Quit");

                Console.Write("Seçiminizi daxil edin: ");
                string input = Console.ReadLine();
                int.TryParse(input, out choice);

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n--- Bütün istifadəçilər ---");
                        foreach (user user in users)
                        {
                            Console.WriteLine(user.GetInfo());
                        }
                        break;

                    case 2:
                        Console.Write("ID daxil edin: ");
                        string idStr = Console.ReadLine();
                        int id;
                        if (int.TryParse(idStr, out id))
                        {
                            bool found = false;
                            foreach (user user in users)
                            {
                                if (user.Id == id)
                                {
                                    Console.WriteLine(user.GetInfo());
                                    found = true;
                                    break;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Bu ID-yə uyğun istifadəçi tapılmadı.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Düzgün ID daxil edin.");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Proqramdan çıxılır...");
                        break;

                    default:
                        Console.WriteLine("Yanlış seçim! Yenidən cəhd edin.");
                        break;
                }

            } while (choice != 0);
        }
    }
}
