using ClassLibrary1;

namespace TestProject1
{
    [TestClass]
    public class ForumTests
    {
        [TestMethod]
        public void AddQuestion_ShouldIncrement_TotalQuestionsCount()
        {
            // Arrange
            ClassLibrary1.Services.Forum forum = new ClassLibrary1.Services.Forum();
            var stats = new ForumStatistics(forum);

            forum.AddQuestion("Q1", "TestUser", "Sample Question Content");

            Assert.AreEqual(1, stats.TotalQuestions);
            Assert.AreEqual(1, stats.GetQuestionsWithoutAnswers());
        }
    }
}