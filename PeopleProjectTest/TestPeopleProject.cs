using NUnit.Framework;
using PeopleProject;
using System.Collections.Generic;

namespace TestPeopleProject
{
    [TestFixture]
    public class PeopleStatisticsTests
    {
        private List<Person> people1;
        private List<Person> people2;

        [SetUp]
        public void Setup()
        {
            people1 = new List<Person>
            {
                new Person(1, "László", 34, false, 72),
                new Person(2, "Mária", 21, true, 91),
                new Person(3, "Zoltán", 26, true, 64)
            };

            people2 = new List<Person>
            {
                new Person(4, "Kata", 19, true, 39),
                new Person(5, "Norbert", 42, false, 58),
                new Person(6, "Ádám", 31, true, 84)
            };
        }

        [Test]
        public void GetAverageAge_PoolA()
        {
            var ps = new PeopleStatistics(people1);
            Assert.That(ps.GetAverageAge(), Is.EqualTo((34 + 21 + 26) / 3.0));
        }

        [Test]
        public void GetAverageAge_PoolB()
        {
            var ps = new PeopleStatistics(people2);
            Assert.That(ps.GetAverageAge(), Is.EqualTo((19 + 42 + 31) / 3.0));
        }

        [Test]
        public void GetNumberOfStudents_PoolA()
        {
            var ps = new PeopleStatistics(people1);
            Assert.That(ps.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void GetNumberOfStudents_PoolB()
        {
            var ps = new PeopleStatistics(people2);
            Assert.That(ps.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void GetPersonWithHighestScore_PoolA()
        {
            var ps = new PeopleStatistics(people1);
            Assert.That(ps.GetPersonWithHighestScore().Name, Is.EqualTo("Mária"));
        }

        [Test]
        public void GetPersonWithHighestScore_PoolB()
        {
            var ps = new PeopleStatistics(people2);
            Assert.That(ps.GetPersonWithHighestScore().Name, Is.EqualTo("Ádám"));
        }

        [Test]
        public void GetAverageScoreOfStudents_PoolA()
        {
            var ps = new PeopleStatistics(people1);
            Assert.That(ps.GetAverageScoreOfStudents(), Is.EqualTo((91 + 64) / 2.0));
        }

        [Test]
        public void GetAverageScoreOfStudents_PoolB()
        {
            var ps = new PeopleStatistics(people2);
            Assert.That(ps.GetAverageScoreOfStudents(), Is.EqualTo((39 + 84) / 2.0));
        }

        [Test]
        public void GetOldestStudent_PoolA()
        {
            var ps = new PeopleStatistics(people1);
            Assert.That(ps.GetOldestStudent().Name, Is.EqualTo("Zoltán"));
        }

        [Test]
        public void GetOldestStudent_PoolB()
        {
            var ps = new PeopleStatistics(people2);
            Assert.That(ps.GetOldestStudent().Name, Is.EqualTo("Ádám"));
        }

        [Test]
        public void IsAnyoneFailing_PoolA()
        {
            var ps = new PeopleStatistics(people1);
            Assert.That(ps.IsAnyoneFailing(), Is.False);
        }

        [Test]
        public void IsAnyoneFailing_PoolB()
        {
            var ps = new PeopleStatistics(people2);
            Assert.That(ps.IsAnyoneFailing(), Is.True);
        }

        [Test]
        public void Setter_ReplaceWithPoolB()
        {
            var ps = new PeopleStatistics(people1);
            ps.People = people2;
            Assert.That(ps.GetNumberOfStudents(), Is.EqualTo(2));
        }

        [Test]
        public void Setter_ReplaceWithPoolA()
        {
            var ps = new PeopleStatistics(people2);
            ps.People = people1;
            Assert.That(ps.GetPersonWithHighestScore().Name, Is.EqualTo("Mária"));
        }
    }
}
