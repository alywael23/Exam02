using System;

namespace ExamSystem
{
    public class MCQQuestion : Question
    {
        public override void Show()
        {
            Console.WriteLine($"{Header}: {Body} ({Mark} Marks)");
            foreach (var answer in Answers)
            {
                Console.WriteLine(answer);
            }
        }

        public override int GetAnswerFromUser()
        {
            Console.Write("Your Answer: ");
            return int.Parse(Console.ReadLine());
        }
    }
}
