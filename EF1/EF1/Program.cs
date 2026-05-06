using System;
using System.Linq;


namespace EF1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new ApplicationDbContext())
            {
                // CREATE
                var user = new User { Name = "Aseel", Price = 100 };
                db.Users.Add(user);
                db.Users.Add(new User { Name = "Sara", Price = 200 });
                db.Users.Add(new User { Name = "Ranim", Price = 50 });

                //Console.WriteLine(db.Database.CanConnect());
                db.SaveChanges();

                // READ
                var users = db.Users.ToList();
                foreach (var u in users)
                {
                    Console.WriteLine($"{u.Id} - {u.Name} - {u.Price}");
                }

                // UPDATE
                var firstUser = db.Users.FirstOrDefault();
                if (firstUser != null)
                {
                    firstUser.Price = 200;
                    db.SaveChanges();
                }

                // DELETE
                var deleteUser = db.Users.FirstOrDefault();
                if (deleteUser != null)
                {
                    db.Users.Remove(deleteUser);
                    db.SaveChanges();
                }

                //Where
                var expensive = db.Users.Where(u => u.Price > 100).ToList();

                // Order By
                var sorted = db.Users.OrderBy(u => u.Price).ToList();

                // select
                var names = db.Users.Select(u => u.Name).ToList();

                Console.WriteLine("Expensive Users:");
                foreach (var u in expensive)
                    Console.WriteLine(u.Name);

                Console.WriteLine("Sorted Users:");
                foreach (var u in sorted)
                    Console.WriteLine($"{u.Name} - {u.Price}");

                Console.WriteLine("Names:");
                foreach (var n in names)
                    Console.WriteLine(n);




            }
        }
    }
}
