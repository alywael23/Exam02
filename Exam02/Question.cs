namespace ExamSystem
{
    public abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public Answer[] Answers { get; set; }
        public Answer RightAnswer { get; set; }

        public abstract void Show();
        public abstract int GetAnswerFromUser();
    }
}
