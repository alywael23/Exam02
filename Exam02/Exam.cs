using System.Collections.Generic;

namespace ExamSystem
{
    public abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();

        public abstract void ShowExam();
    }
}
