using System;
using System.Collections.Generic;
using System.Linq;

namespace PeopleProject
{
    public class PeopleStatistics
    {
        private List<Person> _people;

        public List<Person> People
        {
            private get => _people;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(People));

                _people = value;
            }
        }

        public PeopleStatistics(List<Person> people)
        {
            People = people;
        }

        public double GetAverageAge()
        {
            return _people.Any()
                ? _people.Average(p => p.Age)
                : 0;
        }

        public int GetNumberOfStudents()
        {
            return _people.Count(p => p.IsStudent);
        }

        public Person? GetPersonWithHighestScore()
        {
            return _people
                .OrderByDescending(p => p.Score)
                .FirstOrDefault();
        }

        public double GetAverageScoreOfStudents()
        {
            var totalScore = 0;
            var studentCount = 0;

            foreach (var person in _people)
            {
                if (!person.IsStudent)
                    continue;

                totalScore += person.Score;
                studentCount++;
            }

            return studentCount == 0
                ? 0
                : (double)totalScore / studentCount;
        }

        public Person? GetOldestStudent()
        {
            Person? oldest = null;

            foreach (var person in _people)
            {
                if (!person.IsStudent)
                    continue;

                if (oldest == null || person.Age > oldest.Age)
                    oldest = person;
            }

            return oldest;
        }

        public bool IsAnyoneFailing()
        {
            foreach (var person in _people)
            {
                if (person.Score < 40)
                    return true;
            }

            return false;
        }
    }
}
