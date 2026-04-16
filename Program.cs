using System.Reflection;
using Microsoft.EntityFrameworkCore;
using NLog;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

Console.Clear();

do
{
    // display choices to the user
    Console.WriteLine("1) Add a new Blog");
    Console.WriteLine("2) Display all Blogs");
    Console.WriteLine("3) Create a new Post");
    Console.WriteLine("4) Display all Posts");
    Console.WriteLine("Enter to quit");

    // input selection
    string? choice = Console.ReadLine();
    logger.Info("User choice: {Choice}", choice);

    var db = new DataContext();

    if (choice == "1")
    {
        // Create and save a new Blog
        Console.Write("Enter a name for a new Blog: ");
        var name = Console.ReadLine();

        var blog = new Blog { Name = name };

        db.AddBlog(blog);
        logger.Info("Blog added - {name}", name);
    }
    else if (choice == "2")
    {
        // Display all Blogs from the database
        var query = db.Blogs.OrderBy(b => b.Name);

        Console.WriteLine("All blogs in the database:");
        foreach (var item in query)
        {
            Console.WriteLine(item.Name);
        }
    }
    else if (choice == "3")
    {
        // Create a Post
        Console.Write("Enter the name of the Blog to post to: ");
        var name = Console.ReadLine();

        var selectedBlog = db.Blogs.FirstOrDefault(b => b.Name.ToLower() == name.ToLower());

        if (selectedBlog != null)
        {
            string postName;
            string postContent;

            do
            {
                Console.Write("Enter the Name of the Post: ");
                postName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(postName))
                {
                    Console.WriteLine("Post Name cannot be empty. Please try again.");
                }
            } while (string.IsNullOrWhiteSpace(postName));

            do
            {
                Console.Write("Enter the content for the Post: ");
                postContent = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(postContent))
                {
                    Console.WriteLine("Post Content cannot be empty. Please try again.");
                }
            } while (string.IsNullOrWhiteSpace(postContent));

            var post = new Post { Title = postName, Content = postContent, BlogId = selectedBlog.BlogId };

            db.AddPost(post);
            logger.Info("Post added - {name} to {blog}", postName, name);
        }
        else
        {
            Console.WriteLine("Invalid name of a Blog");
        }
    }
    else if (choice == "4")
    {
        // Display all Posts
        Console.WriteLine("Enter the Blog name you would like to see posts for: ");
        var blogName = Console.ReadLine();

        var blog = db.Blogs.Include(b => b.Posts).FirstOrDefault(b => b.Name.ToLower() == blogName.ToLower());

        if (blog != null)
        {
            int i = 1;
            foreach (var post in blog.Posts)
            {
                Console.Write($"{i}. Blog name: {blogName}, Post title: {post.Title}, Post content: {post.Content}\n");
                i++;
            }
            Console.WriteLine("");
        }
        else
        {
            Console.WriteLine("Invalid Blog name!");
        }
    }
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }
    else
    {
        logger.Info("Invalid choice");
    }

} while (true);

logger.Info("Program ended");
