using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create videos
        Video video1 = new Video();
        video1._title = "Introduction to C#";
        video1._author = "Code Academy";
        video1._length = 600;

        Video video2 = new Video();
        video2._title = "Object-Oriented Programming";
        video2._author = "Tech Tutorials";
        video2._length = 720;

        Video video3 = new Video();
        video3._title = "Data Structures Explained";
        video3._author = "Computer Science Hub";
        video3._length = 900;

        Video video4 = new Video();
        video4._title = "Learning Collections in C#";
        video4._author = "Programming Mastery";
        video4._length = 480;

        // Comments for video 1
        Comment comment1 = new Comment();
        comment1._commenterName = "Alice";
        comment1._commentText = "Great introduction!";

        Comment comment2 = new Comment();
        comment2._commenterName = "Bob";
        comment2._commentText = "Very helpful video.";

        Comment comment3 = new Comment();
        comment3._commenterName = "Charlie";
        comment3._commentText = "Easy to understand.";

        video1.AddComment(comment1);
        video1.AddComment(comment2);
        video1.AddComment(comment3);

        // Comments for video 2
        Comment comment4 = new Comment();
        comment4._commenterName = "David";
        comment4._commentText = "Excellent explanation.";

        Comment comment5 = new Comment();
        comment5._commenterName = "Emma";
        comment5._commentText = "I learned a lot.";

        Comment comment6 = new Comment();
        comment6._commenterName = "Frank";
        comment6._commentText = "Well organized content.";

        video2.AddComment(comment4);
        video2.AddComment(comment5);
        video2.AddComment(comment6);

        // Comments for video 3
        Comment comment7 = new Comment();
        comment7._commenterName = "Grace";
        comment7._commentText = "Very informative.";

        Comment comment8 = new Comment();
        comment8._commenterName = "Henry";
        comment8._commentText = "Thanks for the examples.";

        Comment comment9 = new Comment();
        comment9._commenterName = "Ivy";
        comment9._commentText = "Awesome lesson.";

        video3.AddComment(comment7);
        video3.AddComment(comment8);
        video3.AddComment(comment9);

        // Comments for video 4
        Comment comment10 = new Comment();
        comment10._commenterName = "Jack";
        comment10._commentText = "Collections make sense now.";

        Comment comment11 = new Comment();
        comment11._commenterName = "Karen";
        comment11._commentText = "Very useful tutorial.";

        Comment comment12 = new Comment();
        comment12._commenterName = "Leo";
        comment12._commentText = "Clear and concise.";

        video4.AddComment(comment10);
        video4.AddComment(comment11);
        video4.AddComment(comment12);

        // Store videos in a list
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Display information
        foreach (Video video in videos)
        {
            Console.WriteLine("----------------------------------------");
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