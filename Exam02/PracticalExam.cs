using System;

namespace ExamSystem
{
    public class PracticalExam : Exam
    {
        public override void ShowExam()
        {
            foreach (var q in Questions)
            {
                q.Show();
                int ans = q.GetAnswerFromUser();

                Console.WriteLine($"Right Answer: {q.RightAnswer.AnswerId}\n");
            }
        }
    }
}
