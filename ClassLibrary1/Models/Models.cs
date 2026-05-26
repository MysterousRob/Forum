using System;


namespace ClassLibrary1.Models
{
    public record Question(string Id, string Author, string Content);
    public record Answer(string Id, string QuestionId, string Author, string Content);

    public class QuestionEventArgs : EventArgs
    {
        public Question Question { get; }
        public QuestionEventArgs(Question q) => Question = q;
    }

    public class AnswerEventArgs : EventArgs
    {
        public Answer Answer { get; }
        public Question Question { get; }
        public AnswerEventArgs(Answer a, Question q) { Answer = a; Question = q; }
    }
}
