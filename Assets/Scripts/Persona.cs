using System.Linq;

[System.Serializable]
public class Persona
{
    public string name;
    public Category[] categories;

    public bool GetQuestion(string intent, out Category category, out Question question)
    {
        foreach (Category c in categories)
        {
            if (c.GetQuestion(intent, out question))
            {
                category = c;
                return true;
            }
        }
        category = null;
        question = null;
        return false;
    }

    [System.Serializable]
    public class Category
    {
        public string name;
        public string imageName;
        public Question[] questions;

        public bool IsComplete => questions.All(q => q.Answered);

        public bool GetQuestion(string intent, out Question question)
        {
            question = questions.FirstOrDefault(q => q.IsIntent(intent));
            return question != default(Question);
        }
    }

    [System.Serializable]
    public class Question
    {
        public string intention;
        public string soundName;
        public string severity;
        public Reaction[] reactions;
        public int wrongFacialExpression;
        private bool answered = false;

        public bool Answered => answered;

        public bool IsIntent(string intent)
        {
            return intention.Equals(intent, System.StringComparison.OrdinalIgnoreCase);
        }

        public void SetAnswered()
        {
            answered = true;
        }

        [System.Serializable]
        public class Reaction
        {
            public string name;
            public float start = 0;
            public float end = -1;
        }
    }
}