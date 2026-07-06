using System;

namespace ElearningPlatform
{
    public class LanguageCourse : Course
    {
        public string LanguageName { get; set; }

        public LanguageCourse(int courseID, string courseTitle, int duration,
            double courseFee, string languageName)
            : base(courseID, courseTitle, duration, courseFee)
        {
            LanguageName = languageName;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine("Language Name: " + LanguageName);
            Console.WriteLine();
        }
    }
}