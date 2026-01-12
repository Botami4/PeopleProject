using NUnit.Framework;
using PeopleProject;
using System;
using System.Collections.Generic;

namespace TestPeopleProject
{
    [TestFixture]
    public class PeopleStatisticsTests
    {
        private List<Person> groupA;
        private List<Person> groupB;
        private List<Person> emptyGroup;

        [SetUp]
        public void Init()
        {
            groupA = new List<Person>
            {
                new Person(1, "István", 23, true, 78),
                new Person(2, "Judit", 34, false, 66),
                new Person(3, "Kornél", 29, true, 91)
            };

            groupB = new List<Person>
            {
                new Person(4, "Laura", 41, false, 52),
                new Person(5, "Miklós", 19, true, 44),
                new Person(6, "Noémi", 27, true, 83),
                new Person(7, "Olivér", 33, false, 38),
                new Person(8, "Petra", 22, true, 95)
            };

            emptyGroup = new List<Person>();
        }

        [Test]
        public void GetAverageAge_GroupA()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupA);

            double result = statistics.GetAverageAge();

            Assert.That(result, Is.EqualTo((23 + 34 + 29) / 3.0));
        }

        [Test]
        public void GetAverageAge_GroupB()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupB);

            double result = statistics.GetAverageAge();

            Assert.That(result, Is.EqualTo((41 + 19 + 27 + 33 + 22) / 5.0));
        }

        [Test]
        public void GetAverageAge_EmptyGroup_ThrowsException()
        {
            PeopleStatistics statistics = new PeopleStatistics(emptyGroup);

            Assert.Throws<InvalidOperationException>(() =>
            {
                statistics.GetAverageAge();
            });
        }

        [Test]
        public void GetNumberOfStudents_GroupA()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupA);

            int count = statistics.GetNumberOfStudents();

            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public void GetNumberOfStudents_GroupB()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupB);

            int count = statistics.GetNumberOfStudents();

            Assert.That(count, Is.EqualTo(3));
        }

        [Test]
        public void GetNumberOfStudents_EmptyGroup_ThrowsException()
        {
            PeopleStatistics statistics = new PeopleStatistics(emptyGroup);

            Assert.Throws<InvalidOperationException>(() =>
            {
                statistics.GetNumberOfStudents();
            });
        }

        [Test]
        public void GetPersonWithHighestScore_GroupA()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupA);

            Person result = statistics.GetPersonWithHighestScore();

            Assert.That(result.Name, Is.EqualTo("Kornél"));
        }

        [Test]
        public void GetPersonWithHighestScore_GroupB()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupB);

            Person result = statistics.GetPersonWithHighestScore();

            Assert.That(result.Name, Is.EqualTo("Petra"));
        }

        [Test]
        public void GetPersonWithHighestScore_EmptyGroup_ThrowsException()
        {
            PeopleStatistics statistics = new PeopleStatistics(emptyGroup);

            Assert.Throws<InvalidOperationException>(() =>
            {
                statistics.GetPersonWithHighestScore();
            });
        }

        [Test]
        public void GetAverageScoreOfStudents_GroupA()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupA);

            double average = statistics.GetAverageScoreOfStudents();

            Assert.That(average, Is.EqualTo((78 + 91) / 2.0));
        }

        [Test]
        public void GetAverageScoreOfStudents_GroupB()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupB);

            double average = statistics.GetAverageScoreOfStudents();

            Assert.That(average, Is.EqualTo((44 + 83 + 95) / 3.0));
        }

        [Test]
        public void GetAverageScoreOfStudents_EmptyGroup_ThrowsException()
        {
            PeopleStatistics statistics = new PeopleStatistics(emptyGroup);

            Assert.Throws<InvalidOperationException>(() =>
            {
                statistics.GetAverageScoreOfStudents();
            });
        }

        [Test]
        public void GetOldestStudent_GroupA()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupA);

            Person oldest = statistics.GetOldestStudent();

            Assert.That(oldest.Name, Is.EqualTo("Kornél"));
        }

        [Test]
        public void GetOldestStudent_GroupB()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupB);

            Person oldest = statistics.GetOldestStudent();

            Assert.That(oldest.Name, Is.EqualTo("Noémi"));
        }

        [Test]
        public void GetOldestStudent_EmptyGroup_ThrowsException()
        {
            PeopleStatistics statistics = new PeopleStatistics(emptyGroup);

            Assert.Throws<InvalidOperationException>(() =>
            {
                statistics.GetOldestStudent();
            });
        }

        [Test]
        public void IsAnyoneFailing_GroupA()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupA);

            bool result = statistics.IsAnyoneFailing();

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsAnyoneFailing_GroupB()
        {
            PeopleStatistics statistics = new PeopleStatistics(groupB);

            bool result = statistics.IsAnyoneFailing();

            Assert.That(result, Is.True);
        }

        [Test]
        public void IsAnyoneFailing_EmptyGroup_ThrowsException()
        {
            PeopleStatistics statistics = new PeopleStatistics(emptyGroup);

            Assert.Throws<InvalidOperationException>(() =>
            {
                statistics.IsAnyoneFailing();
            });
        }
    }
}
