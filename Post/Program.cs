using System;
using System.Collections.Generic;

internal class Program
{
    static void Main(string[] args)
    {
        List<User> users = new List<User>();
        List<Post> posts = new List<Post>();

        while (true)
        {
            Console.WriteLine("1) User yaradin");
            Console.WriteLine("2) Post yaradin");
            Console.WriteLine("3) Userlar");
            Console.WriteLine("4) Postlar");
            Console.WriteLine("5) Show User Posts");
            Console.WriteLine("6) Update Useri update et");
            Console.WriteLine("7) Update Postu update et");
            Console.WriteLine("8) Delete Useri silin");
            Console.WriteLine("9) Delete Postu silin");
            Console.WriteLine("10) Cixin");
            Console.Write("Secim: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateUser(users);
                        break;

                    case "2":
                        CreatePost(users, posts);
                        break;

                    case "3":
                        ListUsers(users);
                        break;

                    case "4":
                        ListPosts(posts);
                        break;

                    case "5":
                        ShowUserPosts(posts);
                        break;

                    case "6":
                        UpdateUser(users);
                        break;

                    case "7":
                        UpdatePost(posts);
                        break;

                    case "8":
                        DeleteUser(users);
                        break;

                    case "9":
                        DeletePost(posts);
                        break;

                    case "10":
                        return;

                    default:
                        Console.WriteLine("Yanlis secim");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta bas verdi: " + ex.Message);
            }
        }
    }


    static void ListUsers(List<User> users)
    {

        foreach (var u in users)
        {
            if (!u.IsDeleted)
                Console.WriteLine($"{u.Id} | {u.Name} | {u.Username} | {u.Email}");
        }
    }

    static void ListPosts(List<Post> posts)
    {
        foreach (var p in posts)
        {
            if (!p.IsDeleted)
                Console.WriteLine($"{p.Id} | User: {p.UserId} | {p.Title}");
        }
    }

    static void CreateUser(List<User> users)
    {
        try
        {
            Console.Write("User Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Website: ");
            string website = Console.ReadLine();

            users.Add(new User(id, name, username, email, phone, website));
            Console.WriteLine("User yaradildi");
        }
        catch
        {
            Console.WriteLine("User yaradila bilmedi. Məlumatları duzgun daxil edin.");
        }
    }

    static void CreatePost(List<User> users, List<Post> posts)
    {
        try
        {
            Console.Write("Post UserId: ");
            int uid = int.Parse(Console.ReadLine());

            User u = users.Find(x => x.Id == uid && x.IsDeleted == false);
            if (u == null)
            {
                Console.WriteLine("User tapilmadi");
                return;
            }

            Console.Write("Post Id: ");
            int pid = int.Parse(Console.ReadLine());

            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Body: ");
            string body = Console.ReadLine();

            posts.Add(new Post(pid, uid, title, body));
            Console.WriteLine("Post yaradildi");
        }
        catch
        {
            Console.WriteLine("Post yaradilmadi ");
        }
    }

    static void ShowUserPosts(List<Post> posts)
    {
        try
        {
            Console.Write("User Id: ");
            int uid = int.Parse(Console.ReadLine());

            var list = posts.FindAll(x => x.UserId == uid && x.IsDeleted == false);


            foreach (var p in list)
                Console.WriteLine($"{p.Id} | {p.Title} | {p.Body}");
        }
        catch
        {
            Console.WriteLine("Xeta: İd duzgun daxil edilmeyib");
        }
    }

    static void UpdateUser(List<User> users)
    {
        try
        {
            Console.Write("Update ele: ");
            int uid = int.Parse(Console.ReadLine());

            User u = users.Find(x => x.Id == uid && x.IsDeleted == false);

            if (u == null)
            {
                Console.WriteLine("User yoxdu");
                return;
            }

            Console.Write("Yeni Name: ");
            string name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) u.Name = name;

            Console.Write("Yeni Username: ");
            string username = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(username)) u.Username = username;

            Console.Write("Yeni Email: ");
            string email = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(email)) u.Email = email;

            Console.Write("Yeni Phone: ");
            string phone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(phone)) u.Phone = phone;

            Console.Write("Yeni Website: ");
            string site = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(site)) u.Website = site;

            Console.WriteLine("User update oldu");
        }
        catch
        {
            Console.WriteLine("User update olunmadi");
        }
    }

    static void UpdatePost(List<Post> posts)
    {
        try
        {
            Console.Write("Update Post Id: ");
            int pid = int.Parse(Console.ReadLine());

            Post p = posts.Find(x => x.Id == pid && x.IsDeleted == false);
            if (p == null)
            {
                Console.WriteLine("Post yoxdu");
                return;
            }

            Console.Write("New Title: ");
            string title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title)) p.Title = title;

            Console.Write("New Body: ");
            string body = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(body)) p.Body = body;

            Console.WriteLine("Post update oldu");
        }
        catch
        {
            Console.WriteLine("Post update olunmadi ");
        }
    }

    static void DeleteUser(List<User> users)
    {
        try
        {
            Console.Write("Delete User Id: ");
            int uid = int.Parse(Console.ReadLine());

            User u = users.Find(x => x.Id == uid && x.IsDeleted == false);
            if (u == null)
            {
                Console.WriteLine("User yoxdu ");
                return;
            }

            u.IsDeleted = true;
            Console.WriteLine("User silndi");
        }
        catch
        {
            Console.WriteLine("User silinmedi");
        }
    }

    static void DeletePost(List<Post> posts)
    {
        try
        {
            Console.Write("Delete Post Id: ");
            int pid = int.Parse(Console.ReadLine());

            Post p = posts.Find(x => x.Id == pid && x.IsDeleted == false);
            if (p == null)
            {
                Console.WriteLine("Post yoxdu ");
                return;
            }

            p.IsDeleted = true;
            Console.WriteLine("Post silindi");
        }
        catch
        {
            Console.WriteLine("Post silinmedi");
        }
    }
}



class User
{
    public int Id { get; private set; }
    public string Name { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Website { get; set; }
    public bool IsDeleted { get; set; }

    public User(int id, string name, string username, string email, string phone, string website)
    {
        Id = id;
        Name = name;
        Username = username;
        Email = email;
        Phone = phone;
        Website = website;
        IsDeleted = false;
    }
}


class Post
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public bool IsDeleted { get; set; }

    public Post(int id, int userId, string title, string body)
    {
        Id = id;
        UserId = userId;
        Title = title;
        Body = body;
        IsDeleted = false;
    }
}
bura elave edib butun kodu yeniden yaz  