using System;
using System.Dynamic;

namespace ClassTask
{
    public class Post
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CategoryId { get; set; }
        public void CreatePost(string title, string description, int categoryId)
        {
            Title = title;
            Description = description;
            CategoryId = categoryId;
        }
        private List<Post> posts = new List<Post>();

        public void AddPost(Post post)
        {
            posts.Add(post);
        }

        public void GetAllPosts()
        {
            foreach (var post in posts)
            {
                Console.WriteLine($"Id: {post.Id}, Title: {post.Title}");
            }
        }
        public void GetPostById(int id)
        {
            foreach (var item in posts)
            {
                if (item.Id == id)
                {
                    Console.WriteLine($"Id: {item.Id}, Title: {item.Title}");
                    return;
                }
            }
        }
        public void GetPostsByName(string name)
        {
            foreach (var item in posts)
            {
                if (item.Title == name)
                {
                    Console.WriteLine($"Id: {item.Id}, Title: {item.Title}");
                }
            }
        }
        public void GetPostsByDate(DateTime date)
        {
            foreach (var item in posts)
            {
                if (item.CreatedAt.Date == date.Date)
                {
                    Console.WriteLine($"Id: {item.Id}, Title: {item.Title}");
                }
            }
        }
        public void GetPostsByCategoryId(int categoryId)
        {
            foreach (var item in posts)
            {
                if (item.CategoryId == categoryId)
                {
                    Console.WriteLine($"Id: {item.Id}, Title: {item.Title}");
                }
            }
        }
        public void DeletePost(int id)
        {
            posts.RemoveAll(p => p.Id == id);
        }
    }
}
