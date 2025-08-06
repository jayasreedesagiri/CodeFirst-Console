using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        using (var context = new AppDbContext())
        {
            var user = new User { Username = "admin", Password = "12345" };
            context.Users.Add(user);
            context.SaveChanges();

            var users = context.Users.ToList();

            Console.WriteLine("Users in DB:");
            foreach (var u in users)
            {
                Console.WriteLine($"{u.Id} - {u.Username}");
            }
        }

        Console.ReadLine();
    }
}
