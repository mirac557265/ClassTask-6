using System;
using System.Data;
using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading.Channels;
using System.Xml.Linq;




internal class Program
{
    static void Main(string[] args)
    {
        var deserialize = File.ReadAllText("Users.json");
        List<User> users = JsonSerializer.Deserialize<List<User>>(deserialize);


        while (true)
        {
            
            Console.WriteLine("1 - User Elave Et");
            Console.WriteLine("2 - Post Elave Et");
            Console.WriteLine("3 - User Sil");
            Console.WriteLine("4 - User Goster");
            Console.WriteLine("5 - Post Goster");
            Console.WriteLine("6 - Cix");

            string choice = Console.ReadLine();

            switch (choice)
            {
                
                case "1":
                    {
                        User user = new User();
                        Console.WriteLine("User Id : ");
                        user.UserId(int.Parse(Console.ReadLine()));
                        Console.WriteLine("User Name : ");
                        user.Name = Console.ReadLine();
                        Console.WriteLine("User Username : ");
                        user.Username = Console.ReadLine();
                        Console.WriteLine("User Email : ");
                        user.Email = Console.ReadLine();
                        Console.WriteLine("User Phone : ");
                        user.Phone = int.Parse(Console.ReadLine());
                        Console.WriteLine("User Website : ");
                        user.WebSite = Console.ReadLine();
                        users.Add(user);
                        break;
                    }
                case "2":
                    {
                        Post post = new Post();
                        Console.WriteLine("User Id : ");

                        if (int.TryParse(Console.ReadLine(), out int postUserId))
                        {
                            post.UserId = postUserId;
                            bool userFound = false;

                            foreach (var user in users)
                            {
                                if (user.GetUserId() == post.UserId)
                                {
                                    Console.WriteLine("Title : ");
                                    post.Title = Console.ReadLine();
                                    Console.WriteLine("Body : ");
                                    post.Body = Console.ReadLine();

                                    user.Post = post;
                                    userFound = true;
                                    break;
                                }
                            }

                            if (!userFound)
                            {
                                Console.WriteLine("Bele id yoxdur");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Id sehvdir");
                        }

                        break;
                    }
                case "3":
                    {
                        Console.WriteLine("Silinen Id : ");
                        int deletedId = int.Parse(Console.ReadLine());
                        int delete = users.RemoveAll(u => u.Id == deletedId);
                        break;
                    }
                case "4":
                    {
                        Console.WriteLine("User ID : ");
                        int ID = int.Parse(Console.ReadLine());
                        foreach (var user in users)
                        {
                            if (user.Id == ID)
                            {
                                Console.WriteLine(user.Id + " , " + user.Email + " , " + user.Name + " , " + user.WebSite + " , " + user.Phone);
                            }
                        }
                        break;
                    }
                case "5":
                    {

                        Console.WriteLine("Post ID : ");
                        int ID = int.Parse(Console.ReadLine());
                        foreach (var user in users)
                            {
                            if (user.Post.UserId == ID)
                            {
                                Console.WriteLine(user.Post.Title + " , " + user.Post.Body);
                            }
                        }
                        
                        break;
                    }
                case "6":
                    {

                        return;
                    }
                default:
                    break;
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };
            string json = JsonSerializer.Serialize(users , options);

            File.WriteAllText("Users.json", json);

        }


    }
    

}

class User 
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Username { get; set; }

    public string Email  { get; set; }

    public int Phone {  get; set; }

    public string WebSite { get; set; }

    public Post Post { get; set; }

    public void UserId(int id)
    {
        Id = id;
    }
    public int GetUserId()
    {
        return Id;
    }

}

class Post
{
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }

    
}




