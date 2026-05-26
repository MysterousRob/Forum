using System;
using ClassLibrary1.Models;
using ClassLibrary1.Services;

namespace ClassLibrary1
{
    public class User
    {
        public string Login { get; }
        public bool SubscribedToAll { get; set; }
        public bool SubscribedToOwn { get; set; }

        public User(string login, Forum forum, bool subAll = false, bool subOwn = false)
        {
            Login = login;
            SubscribedToAll = subAll;
            SubscribedToOwn = subOwn;

            forum.QuestionAdded += HandleQuestionAdded;
            forum.AnswerAdded += HandleAnswerAdded;
        }

        private void HandleQuestionAdded(object sender, QuestionEventArgs e)
        {
            if (SubscribedToAll)
                Console.WriteLine($"Notification to {Login}: Użytkownik {e.Question.Author} dodał pytanie {e.Question.Id}");
        }

        private void HandleAnswerAdded(object sender, AnswerEventArgs e)
        {
            bool isMyQuestion = e.Question.Author == this.Login;

            if (SubscribedToAll)
            {
                Console.WriteLine($"Notification to {Login}: Użytkownik {e.Answer.Author} udzielił odpowiedzi {e.Answer.Id} na pytanie {e.Answer.QuestionId} zadane przez użytkownika {e.Question.Author}");
            }
            else if (SubscribedToOwn && isMyQuestion)
            {
                Console.WriteLine($"Notification to {Login}: Użytkownik {e.Answer.Author} udzielił odpowiedzi {e.Answer.Id} na Twoje pytanie {e.Answer.QuestionId}");
            }
        }
    }
}