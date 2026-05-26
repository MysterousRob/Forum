using System;
using System.Collections.Generic;
using System.Linq;
using ClassLibrary1.Models;

namespace ClassLibrary1.Services
{
    public class Forum
    {
        private List<Question> _questions = new();
        private List<Answer> _answers = new();

        public event EventHandler<QuestionEventArgs> QuestionAdded;
        public event EventHandler<AnswerEventArgs> AnswerAdded;

        public void AddQuestion(string id, string author, string content)
        {
            var q = new Question(id, author, content);
            _questions.Add(q);
            QuestionAdded?.Invoke(this, new QuestionEventArgs(q));
        }

        public void AddAnswer(string id, string qId, string author, string content)
        {
            var q = _questions.FirstOrDefault(x => x.Id == qId);
            if (q == null) throw new Exception("Question not found.");

            var a = new Answer(id, qId, author, content);
            _answers.Add(a);
            AnswerAdded?.Invoke(this, new AnswerEventArgs(a, q));
        }

        public IEnumerable<Question> GetQuestions() => _questions;
        public IEnumerable<Answer> GetAnswersForQuestion(string qId) => _answers.Where(a => a.QuestionId == qId);
        public Question GetQuestion(string qId) => _questions.FirstOrDefault(x => x.Id == qId);
    }
}