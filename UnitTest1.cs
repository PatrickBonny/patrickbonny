using NUnit.Framework;
using System.Collections.Generic;
using System;
using Nastya;
namespace Tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.IsEmpty(ISorter.Sort(new List<IComparable>()));//проверка на отсутствие элементов
        }

        [Test]
        public void Test2()
        {
            var comparables = new IComparable[] { 1, 2, 3,4,5 };
            Assert.AreEqual(ISorter.Sort(new List<IComparable> { 3,4, 2,5, 1 }), comparables);//сравнение коллекции(1,2,3) и отсортированной коллекции(3,2,1)
        }

        [Test]
        public void Test3()//така€ же проверка но с linkedlist'ом
        {
            var comparables = new IComparable[] { 1, 2, 3,4,5 };
            var linkedList = new LinkedList<IComparable>();

            for (var i = 0; i < 5; i++) { linkedList.AddLast(5 - i); }

            Assert.AreEqual(ISorter.Sort(linkedList), comparables);
        }

        [Test]
        public void Test4()//сортировка с повтор€ющимес€ элементами
        {
            var comparables = new IComparable[] { 1, 2,2,2, 2 };
            Assert.AreEqual(ISorter.Sort(new List<IComparable> { 2, 2,2,2,1}), comparables);
        }

        [Test]
        public void Test5()//проверка на сортировку по алфавиту
        {
            var comparables = new IComparable[] { "AB", "BA", "BC" };

            var hashSet = new HashSet<IComparable> { "BA", "AB", "BC" };

            Assert.AreEqual(ISorter.Sort(hashSet), comparables);
        }
    }
}