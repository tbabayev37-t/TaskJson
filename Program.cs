using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json;

namespace TaskJson
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool temp = true;
            while (temp)
            {
                Console.WriteLine("----------Menu----------");
                Console.WriteLine("1.Show all users");
                Console.WriteLine("2.Create user");
                Console.WriteLine("3.Delete user");
                Console.WriteLine("4.Update");
                Console.Write("Choice: ");

                

                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        List<User> users = new List<User>
           {
               new User(1, "Vaqif", "Vaqi2315", "alahverdiyev@gmail.com","0508557496", null),
               new User(2, "Vahid", "Vd215qif", "ddddggg@gmail.com","0589557736", null)
           };

                        string path = Path.Combine(Directory.GetCurrentDirectory(), "user.json");
                        //Console.WriteLine(path);
                        string json = JsonConvert.SerializeObject(users, Formatting.Indented);
                        File.WriteAllText(path, json);
                        Console.WriteLine("Melumat jsona yazildi");


                        string jsonData = File.ReadAllText(path);
                        List<User> users1 = JsonConvert.DeserializeObject<List<User>>(jsonData);

                        foreach (User user in users1)
                        {
                            Console.WriteLine($"ADI: {user.Name}, SOYADI: {user.Email}, USERNAME: {user.Email}, PHONE: {user.Phone}");
                        }break;

                    case 2:
                        List<User> users2 = new List<User>();
                        Console.Write("Ad: ");
                        string name = Console.ReadLine();
                        users2.Add(name);
                        Console.Write("Soyad: ");
                        string surname = Console.ReadLine();
                        Console.Write("Istifadeci adi: ");
                        string username = Console.ReadLine();
                        

                       
                        break;



                }


            }

        }
    }
}

