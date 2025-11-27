using System;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        List<Video> videoList = new List<Video>();

        Video v1 = new Video("Intro to C#","Ariel",300 );
        Video v2 = new Video("How to cook Rice","ChefJose",420);
        Video v3 = new Video("Rafting Adventure","Zona Rafting",600);


        v1.AddComment(new Comment("Nelson","Great explanation!"));
        v1.AddComment(new Comment("Ana","Very Helpful"));
        v1.AddComment(new Comment("Mary","Thanks"));


        v2.AddComment(new Comment("Christhopher","Yummy recipe"));
        v2.AddComment(new Comment("Cloie","I Tried it and it works"));
        v2.AddComment(new Comment("Peter","What rice did you use"));


        v3.AddComment(new Comment("Sammy","Amazing view!"));
        v3.AddComment(new Comment("Christhian","I Want to go!"));
        v3.AddComment(new Comment("Kale","Where is this located?"));



        videoList.Add(v1);
        videoList.Add(v2);
        videoList.Add(v3);


        foreach (Video video in videoList)
        {
           video.DisplayInfo();


            List<Comment> comments = video.GetComments();
            foreach (Comment comment in comments)
            {
                comment.DisplayCommentInfo();
            }

            Console.WriteLine(new string('-',40));

        }






    }
}

