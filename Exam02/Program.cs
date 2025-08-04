using System;
using System.Collections.Generic;

namespace ExamSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Exam02
            Subject subject = new Subject();

            Console.Write("Enter Exam Type (1 for Final, 2 for Practical): ");
            int examType = int.Parse(Console.ReadLine());

            Console.Write("Enter Student ID: ");
            subject.SubjectId = int.Parse(Console.ReadLine());

            Console.Write("Enter Subject Name: ");
            subject.SubjectName = Console.ReadLine();

            Exam exam;

            if (examType == 1)
            {
                exam = new FinalExam();
                exam.Time = 60;
                exam.NumberOfQuestions = 5;

                exam.Questions.Add(new MCQQuestion
                {
                    Header = "MCQ",
                    Body = "5 + 3 = ?",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "6"),
                        new Answer(2, "8"),
                        new Answer(3, "9")
                    },
                    RightAnswer = new Answer(2, "8")
                });

                exam.Questions.Add(new MCQQuestion
                {
                    Header = "MCQ",
                    Body = "10 - 6 = ?",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "4"),
                        new Answer(2, "6"),
                        new Answer(3, "5")
                    },
                    RightAnswer = new Answer(1, "4")
                });

                exam.Questions.Add(new MCQQuestion
                {
                    Header = "MCQ",
                    Body = "3 * 4 = ?",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "12"),
                        new Answer(2, "9"),
                        new Answer(3, "6")
                    },
                    RightAnswer = new Answer(1, "12")
                });

                exam.Questions.Add(new TrueFalseQuestion
                {
                    Header = "True/False",
                    Body = "7 + 2 = 10",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "True"),
                        new Answer(2, "False")
                    },
                    RightAnswer = new Answer(2, "False")
                });

                exam.Questions.Add(new TrueFalseQuestion
                {
                    Header = "True/False",
                    Body = "8 / 4 = 2",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "True"),
                        new Answer(2, "False")
                    },
                    RightAnswer = new Answer(1, "True")
                });
            }
            else
            {
                exam = new PracticalExam();
                exam.Time = 30;
                exam.NumberOfQuestions = 2;

                exam.Questions.Add(new MCQQuestion
                {
                    Header = "MCQ",
                    Body = "6 * 2 = ?",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "12"),
                        new Answer(2, "8"),
                        new Answer(3, "10")
                    },
                    RightAnswer = new Answer(1, "12")
                });

                exam.Questions.Add(new MCQQuestion
                {
                    Header = "MCQ",
                    Body = "9 - 4 = ?",
                    Mark = 10,
                    Answers = new Answer[]
                    {
                        new Answer(1, "6"),
                        new Answer(2, "5"),
                        new Answer(3, "4")
                    },
                    RightAnswer = new Answer(2, "5")
                });
            }

            subject.CreateExam(exam);
            subject.ShowSubjectExam();
        }
    }
}
