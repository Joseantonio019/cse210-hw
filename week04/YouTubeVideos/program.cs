using System;
using System.Collections.Generic;

public class Comment
{
    public string _commenterName = "";
    public string _commentText = "";
}

public class Video
{
    public string _title = "";
    public string _author = "";
    public int _length = 0;
    public List<Comment> _comments = new List<Comment>();

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Video 1
        Video video1 = new Video();
        video1._title = "Introduction to C#";
        video1._author = "Code Academy";
        video1._length = 600;

        video1.AddComment(new Comment
        {
            _commenterName = "Alice",
            _commentText = "Great introduction!"
        });

        video1.AddComment(new Comment
        {
            _commenterName = "Bob",
            _commentText = "Very helpful video."
        });

        video1.AddComment(new Comment
        {
            _commenterName = "Charlie",
            _commentText = "Easy to understand."
        });

        // Video 2
        Video video2 = new Video();
        video2._title = "Object-Oriented Programming";
        video2._author = "Tech Tutorials";
        video2._length = 720;

        video2.AddComment(new Comment
        {
            _commenterName = "David",
            _commentText = "Excellent explanation."
        });

        video2.AddComment(new Comment
        {
            _commenterName = "Emma",
            _commentText = "I learned a lot."
        });

        video2.AddComment(new Comment
        {
            _commenterName = "Frank",
            _commentText = "Well organized content."
        });

        // Video 3
        Video video3 = new Video();
        video3._title = "Data Structures Explained";
        video3._author = "Computer Science Hub";
        video3._length = 900;

        video3.AddComment(new Comment
        {
            _commenterName = "Grace",
            _commentText = "Very informative."
        });

        video3.AddComment(new Comment
        {
            _commenterName = "Henry",
            _commentText = "Thanks for the examples."
        });

        video3.AddComment(new Comment
        {
            _commenterName = "Ivy",
            _commentText = "Awesome lesson."
        });

        // Video 4
        Video video4 = new Video();
        video4._title = "Learning Collections in C#";
        video4._author = "Programming Mastery";
        video4._length = 480;

        video4.AddComment(new Comment
        {
            _commenterName = "Jack",
            _commentText = "Collections make sense now."
        });

        video4.AddComment(new Comment
        {
            _commenterName = "Karen",
            _commentText = "Very useful tutorial."
        });

        video4.AddComment(new Comment
        {
            _commenterName = "Leo",
            _commentText = "Clear and concise."
        });

        // List of videos
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Display videos and comments
        foreach (Video video in videos)
        {
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine($"Title: {video._title}");
            Console.WriteLine($"Author: {video._author}");
            Console.WriteLine($"Length (seconds): {video._length}");
            Console.WriteLine($"Number of Comments: {video.GetCommentCount()}");

            Console.WriteLine("Comments:");

            foreach (Comment comment in video._comments)
            {
                Console.WriteLine($"- {comment._commenterName}: {comment._commentText}");
            }

            Console.WriteLine();
        }
    }
}