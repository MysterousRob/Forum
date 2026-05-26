using ClassLibrary1.Models;
using ClassLibrary1.Services;
using System;
using System.Collections.Generic;

namespace ClassLibrary1
{
    public class ForumStatistics
    {
        public int TotalQuestions { get; private set; }
        public int TotalAnswers { get; private set; }
        public int QuestionsWithAnswersCount { get; private set; }

        private HashSet<string> _questionsWithAnswers = new();

        public ForumStatistics(Forum forum)
        {
            forum.QuestionAdded += OnQuestionAdded;
            forum.AnswerAdded += OnAnswerAdded;
        }

        private void OnQuestionAdded(object sender, QuestionEventArgs e) => TotalQuestions++;

        private void OnAnswerAdded(object sender, AnswerEventArgs e)
        {
            TotalAnswers++;
            if (_questionsWithAnswers.Add(e.Answer.QuestionId))
            {
                QuestionsWithAnswersCount++;
            }
        }

        public double GetAverageAnswersPerQuestion() =>
            TotalQuestions == 0 ? 0 : (double)TotalAnswers / TotalQuestions;

        public int GetQuestionsWithoutAnswers() => TotalQuestions - QuestionsWithAnswersCount;

        public void PrintStats()
        {
            Console.WriteLine($"[STATS] Q: {TotalQuestions} | A: {TotalAnswers} | Avg A/Q: {GetAverageAnswersPerQuestion():F2} | Q w/o A: {GetQuestionsWithoutAnswers()}");
        }
    }
}
