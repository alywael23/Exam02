using System;

namespace ExamSystem
{
    public class Subject
    {
        public int SubjectId { get; set; } // Student ID
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }

        public void ShowSubjectExam()
        {
            Console.WriteLine($"Student ID: {SubjectId}");
            Console.WriteLine($"Subject: {SubjectName}\n");
            Exam.ShowExam();
        }
    }
}
