using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videosList = new List<Video>();

        Video video1 = new Video("Introduction to C#", "John Doe", 600);
        Video video2 = new Video("Understanding Abstraction", "Jane Smith", 850);
        Video video3 = new Video("Object Oriented Programming Basics", "Michael Brown", 900);

        videosList.Add(video1);
        videosList.Add(video2);
        videosList.Add(video3);

        video1.AddComment(new Comment("David", "This video helped me understand C# better!"));
        video1.AddComment(new Comment("Sarah", "Very informative, thank you!"));
        video1.AddComment(new Comment("Mike", "Please make more tutorials like this."));

        video2.AddComment(new Comment("Lucy", "Finally I understand abstraction."));
        video2.AddComment(new Comment("Tom", "Great explanation!"));
        video2.AddComment(new Comment("Ben", "Helped me finish my assignment."));

        video3.AddComment(new Comment("Anna", "Very easy to understand."));
        video3.AddComment(new Comment("Chris", "Great content."));
        video3.AddComment(new Comment("Emma", "Looking forward to more videos."));

        foreach (Video video in videosList)
        {
            video.DisplayVideoDetails();
        }
    }
}
