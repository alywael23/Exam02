using System;

namespace ExamSystem
{
    public class FinalExam : Exam
    {
        public override void ShowExam()
        {
            int total = 0;
            int grade = 0;

            foreach (var q in Questions)
            {
                q.Show();
                int ans = q.GetAnswerFromUser();

                if (ans == q.RightAnswer.AnswerId)
                {
                    grade += q.Mark;
                }

                total += q.Mark;
                Console.WriteLine();
            }

            Console.WriteLine($"Your Grade: {grade}/{total}");
        }
    }
}
