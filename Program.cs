using System;
using System.Collections.Generic;

namespace ElearningPlatform
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Course> courses = new List<Course>()
            {
                new ProgrammingCourse(101, "C# Programming", 40, 5000, "C#"),
                new ProgrammingCourse(102, "Java Programming", 45, 5500, "Java"),

                new LanguageCourse(201, "Spoken English", 30, 3000, "English"),
                new LanguageCourse(202, "Basic French", 35, 3500, "French"),

                new DesignCourse(301, "UI/UX Design", 50, 6000, "Figma"),
                new DesignCourse(302, "Graphic Design", 40, 5000, "Photoshop")
            };

            Console.WriteLine("===== E-Learning Platform Courses =====\n");

            foreach (Course course in courses)
            {
                course.DisplayCourseDetails();
                Console.WriteLine("----------------------------");
            }

            Console.ReadKey();
        }
    }
}