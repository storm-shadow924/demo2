using System;

namespace ElearningPlatform
{
    public class ProgrammingCourse : Course
    {
        public string ProgrammingLanguage { get; set; }

        public ProgrammingCourse(int courseID, string courseTitle, int duration,
            double courseFee, string programmingLanguage)
            : base(courseID, courseTitle, duration, courseFee)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine("Programming Language: " + ProgrammingLanguage);
            Console.WriteLine();
        }
    }
}