using System;

namespace ElearningPlatform
{
    public class DesignCourse : Course
    {
        public string DesignTool { get; set; }

        public DesignCourse(int courseID, string courseTitle, int duration,
                            double courseFee, string designTool)
            : base(courseID, courseTitle, duration, courseFee)
        {
            DesignTool = designTool;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine("Design Tool: " + DesignTool);
            Console.WriteLine();
        }
    }
}