using System;

namespace ExamSystem
{
    public class TrueFalseQuestion : Question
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
            Console.Write("Your Answer (1 for True, 2 for False): ");
            return int.Parse(Console.ReadLine());
        }
    }
}
