using System;

namespace PeopleProject
{
    public class Person
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public bool IsStudent { get; set; }
        public int Score { get; set; }

        public Person(int ID, string Name, int Age, bool IsStudent, int Score)
        {
            this.ID = ID;
            this.Name = Name;
            this.Age = Age;
            this.IsStudent = IsStudent;
            this.Score = Score;
        }
    }
}
