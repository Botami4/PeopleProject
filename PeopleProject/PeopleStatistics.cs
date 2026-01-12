using System;
using System.Collections.Generic;
using System.Linq;

namespace PeopleProject
{
    public class PeopleStatistics
    {
        private List<Person> _people = new List<Person>();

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

        private void ThrowIfEmpty()
        {
            if (_people.Count == 0)
                throw new InvalidOperationException("The people list is empty.");
        }

        public double GetAverageAge()
        {
            ThrowIfEmpty();

            int sum = 0;
            foreach (Person person in _people)
            {
                sum += person.Age;
            }

            return (double)sum / _people.Count;
        }

        public int GetNumberOfStudents()
        {
            ThrowIfEmpty();

            int count = 0;
            foreach (Person person in _people)
            {
                if (person.IsStudent)
                    count++;
            }

            return count;
        }

        public Person GetPersonWithHighestScore()
        {
            ThrowIfEmpty();

            Person highest = _people[0];

            for (int i = 1; i < _people.Count; i++)
            {
                if (_people[i].Score > highest.Score)
                    highest = _people[i];
            }

            return highest;
        }

        public double GetAverageScoreOfStudents()
        {
            ThrowIfEmpty();

            int scoreSum = 0;
            int studentCount = 0;

            foreach (Person person in _people)
            {
                if (!person.IsStudent)
                    continue;

                scoreSum += person.Score;
                studentCount++;
            }

            if (studentCount == 0)
                throw new InvalidOperationException("No students in the list.");

            return (double)scoreSum / studentCount;
        }

        public Person GetOldestStudent()
        {
            ThrowIfEmpty();

            Person? oldest = null;

            foreach (Person person in _people)
            {
                if (!person.IsStudent)
                    continue;

                if (oldest == null || person.Age > oldest.Age)
                    oldest = person;
            }

            if (oldest == null)
                throw new InvalidOperationException("No students in the list.");

            return oldest;
        }

        public bool IsAnyoneFailing()
        {
            ThrowIfEmpty();

            foreach (Person person in _people)
            {
                if (person.Score < 40)
                    return true;
            }

            return false;
        }
    }
}