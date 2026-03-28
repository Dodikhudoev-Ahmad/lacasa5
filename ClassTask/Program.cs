using ClassTask;

Post post1 = new Post();
post1.Id = 1;
post1.CreatePost("Post 1", "Best Post", 1);

Post service = new Post();
service.AddPost(post1);

service.GetAllPosts();
service.GetPostById(1);