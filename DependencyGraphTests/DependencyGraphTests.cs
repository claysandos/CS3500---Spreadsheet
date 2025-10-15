using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpreadsheetUtilities;


namespace DevelopmentTests
{
    /// <summary>
    /// Author:    Clay Sandos
    /// Partner:   None
    /// Date:      January 19, 2024
    /// Course:    CS3500, University of Utah, School of Computing
    /// Copyright: CS3500 & Clay Sandos - This work may not
    ///            be copied for use in Academic Coursework.
    /// 
    /// I, Clay Sandos, certify that I wrote this code from scratch and
    /// did not copy it in part or whole from another source. All
    /// references used in the completion of the assignments are cited
    /// in my README file.
    /// 
    /// File Contents
    ///
    /// This DependencyGraphTests MSTest project tests methods of DependencyGraph for use in my Spreadsheet program.
    /// 
    /// </summary>
    [TestClass()]
    public class DependencyGraphTest
    {
        /// <summary>
        /// Empty graph should contain nothing
        ///</summary>
        [TestMethod()]
        public void SimpleEmptyTest()
        {
            DependencyGraph t = new DependencyGraph();
            Assert.AreEqual(0, t.Size);
        }


        /// <summary>
        /// Empty graph should contain nothing
        ///</summary>
        [TestMethod()]
        public void SimpleEmptyRemoveTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "y");
            Assert.AreEqual(1, t.Size);
            t.RemoveDependency("x", "y");
            Assert.AreEqual(0, t.Size);
        }


        /// <summary>
        /// Empty graph should contain nothing
        ///</summary>
        [TestMethod()]
        public void EmptyEnumeratorTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "y");
            IEnumerator<string> e1 = t.GetDependees("y").GetEnumerator();
            Assert.IsTrue(e1.MoveNext());
            Assert.AreEqual("x", e1.Current);
            IEnumerator<string> e2 = t.GetDependents("x").GetEnumerator();
            Assert.IsTrue(e2.MoveNext());
            Assert.AreEqual("y", e2.Current);
            t.RemoveDependency("x", "y");
            Assert.IsFalse(t.GetDependees("y").GetEnumerator().MoveNext());
            Assert.IsFalse(t.GetDependents("x").GetEnumerator().MoveNext());
        }


        /// <summary>
        /// Replace on an empty DG shouldn't fail
        ///</summary>
        [TestMethod()]
        public void SimpleReplaceTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "y");
            Assert.AreEqual(t.Size, 1);
            t.RemoveDependency("x", "y");
            t.ReplaceDependents("x", new HashSet<string>());
            t.ReplaceDependees("y", new HashSet<string>());
        }


        ///<summary>
        /// It should be possibe to have more than one DG at a time.
        ///</summary>
        [TestMethod()]
        public void StaticTest()
        {
            DependencyGraph t1 = new DependencyGraph();
            DependencyGraph t2 = new DependencyGraph();
            t1.AddDependency("x", "y");
            Assert.AreEqual(1, t1.Size);
            Assert.AreEqual(0, t2.Size);
        }


        /// <summary>
        /// Non-empty graph contains something
        ///</summary>
        [TestMethod()]
        public void SizeTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "b");
            t.AddDependency("a", "c");
            t.AddDependency("c", "b");
            t.AddDependency("b", "d");
            Assert.AreEqual(4, t.Size);
        }


        /// <summary>
        /// Non-empty graph contains something
        ///</summary>
        [TestMethod()]
        public void EnumeratorTest()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("a", "b");
            t.AddDependency("a", "c");
            t.AddDependency("c", "b");
            t.AddDependency("b", "d");

            IEnumerator<string> e = t.GetDependees("a").GetEnumerator();
            Assert.IsFalse(e.MoveNext());

            e = t.GetDependees("b").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            String s1 = e.Current;
            Console.WriteLine("First dependee: " + s1);
            Assert.IsTrue(e.MoveNext());
            String s2 = e.Current;
            Assert.IsFalse(e.MoveNext());
            Assert.IsTrue(((s1 == "a") && (s2 == "c")) || ((s1 == "c") && (s2 == "a")));

            e = t.GetDependees("c").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("a", e.Current);
            Assert.IsFalse(e.MoveNext());

            e = t.GetDependees("d").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("b", e.Current);
            Assert.IsFalse(e.MoveNext());
        }


        /// <summary>
        /// Non-empty graph contains something
        ///</summary>
        [TestMethod()]
        public void ReplaceThenEnumerate()
        {
            DependencyGraph t = new DependencyGraph();
            t.AddDependency("x", "b");
            t.AddDependency("a", "z");
            t.ReplaceDependents("b", new HashSet<string>());
            t.AddDependency("y", "b");
            t.ReplaceDependents("a", new HashSet<string>() { "c" });
            t.AddDependency("w", "d");
            t.ReplaceDependees("b", new HashSet<string>() { "a", "c" });
            t.ReplaceDependees("d", new HashSet<string>() { "b" });

            IEnumerator<string> e = t.GetDependees("a").GetEnumerator();
            Assert.IsFalse(e.MoveNext());

            e = t.GetDependees("b").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            String s1 = e.Current;
            Assert.IsTrue(e.MoveNext());
            String s2 = e.Current;
            Assert.IsFalse(e.MoveNext());
            Assert.IsTrue(((s1 == "a") && (s2 == "c")) || ((s1 == "c") && (s2 == "a")));

            e = t.GetDependees("c").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("a", e.Current);
            Assert.IsFalse(e.MoveNext());

            e = t.GetDependees("d").GetEnumerator();
            Assert.IsTrue(e.MoveNext());
            Assert.AreEqual("b", e.Current);
            Assert.IsFalse(e.MoveNext());
        }


        /// <summary>
        /// Using lots of data
        ///</summary>
        [TestMethod()]
        public void StressTest()
        {
            // Dependency graph
            DependencyGraph t = new DependencyGraph();

            // A bunch of strings to use
            const int SIZE = 200;
            string[] letters = new string[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                letters[i] = ("" + (char)('a' + i));
            }

            // The correct answers
            HashSet<string>[] dents = new HashSet<string>[SIZE];
            HashSet<string>[] dees = new HashSet<string>[SIZE];
            for (int i = 0; i < SIZE; i++)
            {
                dents[i] = new HashSet<string>();
                dees[i] = new HashSet<string>();
            }

            // Add a bunch of dependencies
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = i + 1; j < SIZE; j++)
                {
                    t.AddDependency(letters[i], letters[j]);
                    dents[i].Add(letters[j]);
                    dees[j].Add(letters[i]);
                }
            }

            // Remove a bunch of dependencies
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = i + 4; j < SIZE; j += 4)
                {
                    t.RemoveDependency(letters[i], letters[j]);
                    dents[i].Remove(letters[j]);
                    dees[j].Remove(letters[i]);
                }
            }

            // Add some back
            for (int i = 0; i < SIZE; i++)
            {
                for (int j = i + 1; j < SIZE; j += 2)
                {
                    t.AddDependency(letters[i], letters[j]);
                    dents[i].Add(letters[j]);
                    dees[j].Add(letters[i]);
                }
            }

            // Remove some more
            for (int i = 0; i < SIZE; i += 2)
            {
                for (int j = i + 3; j < SIZE; j += 3)
                {
                    t.RemoveDependency(letters[i], letters[j]);
                    dents[i].Remove(letters[j]);
                    dees[j].Remove(letters[i]);
                }
            }

            // Make sure everything is right
            for (int i = 0; i < SIZE; i++)
            {
                Assert.IsTrue(dents[i].SetEquals(new HashSet<string>(t.GetDependents(letters[i]))));
                Assert.IsTrue(dees[i].SetEquals(new HashSet<string>(t.GetDependees(letters[i]))));
            }
        }


        /// <summary>
        /// Tests all methods of the DependencyGraph
        /// </summary>
        [TestMethod()]
        public void comprehensiveTest()
        {
            // Tests size
            DependencyGraph dg1 = new DependencyGraph();
            Assert.AreEqual(dg1.Size, 0);
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            Assert.AreEqual(dg1.Size, 2);
            dg1.RemoveDependency("b", "c");
            dg1.RemoveDependency("a", "b");
            Assert.AreEqual(dg1.Size, 0);

            // Tests indexer size
            dg1.AddDependency("a", "b");
            Assert.AreEqual(dg1["b"], 1);
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "b");
            Assert.AreEqual(dg1["b"], 2);
            dg1.RemoveDependency("c", "b");
            Assert.AreEqual(dg1["b"], 1);
            dg1.RemoveDependency("b", "c");
            dg1.RemoveDependency("a", "b");
            Assert.AreEqual(dg1["b"], 0);

            // Tests HasDependents
            Assert.IsFalse(dg1.HasDependents("z"));
            dg1.AddDependency("a", "b");
            Assert.IsTrue(dg1.HasDependents("a"));
            Assert.IsFalse(dg1.HasDependents("b"));
            dg1.RemoveDependency("a", "b");
            Assert.IsFalse(dg1.HasDependents("a"));

            // Tests HasDependees
            Assert.IsFalse(dg1.HasDependees("z"));
            dg1.AddDependency("a", "b");
            Assert.IsTrue(dg1.HasDependees("b"));
            Assert.IsFalse(dg1.HasDependees("a"));
            dg1.RemoveDependency("a", "b");
            Assert.IsFalse(dg1.HasDependees("b"));

            // Tests GetDependents
            Assert.AreEqual(dg1.GetDependents("a").Count(), 0);
            dg1.AddDependency("a","c");
            dg1.AddDependency("a", "d");
            dg1.AddDependency("a", "e");
            Assert.AreEqual(dg1.GetDependents("a").Count(), 3);
            dg1.RemoveDependency("a", "e");
            Assert.AreEqual(dg1.GetDependents("a").Count(), 2);
            dg1.RemoveDependency("a", "d");
            dg1.RemoveDependency("a", "c");
            Assert.AreEqual(dg1.GetDependents("a").Count(), 0);

            // Tests GetDependees
            Assert.AreEqual(dg1.GetDependees("b").Count(), 0);
            dg1.AddDependency("a", "b");
            dg1.AddDependency("c", "b");
            dg1.AddDependency("d", "b");
            Assert.AreEqual(dg1.GetDependees("b").Count(), 3);
            dg1.RemoveDependency("d", "b");
            Assert.AreEqual(dg1.GetDependees("b").Count(), 2);
            dg1.RemoveDependency("c", "b");
            dg1.RemoveDependency("a", "b");
            Assert.AreEqual(dg1.GetDependees("b").Count(), 0);

            // Tests AddDependency
            // (Add duplicate to set)
            dg1.AddDependency("a", "b");
            Assert.AreEqual(dg1.Size, 1);
            dg1.AddDependency("a", "b");
            Assert.AreEqual(dg1.Size, 1);
            dg1.RemoveDependency("a", "b");
            Assert.AreEqual(dg1.Size, 0);

            // (Sets already exist)
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");
            dg1.AddDependency("d", "e");
            Assert.AreEqual(dg1.Size, 4);
            Assert.IsFalse(dg1.GetDependees("d").Contains("b"));
            Assert.IsFalse(dg1.GetDependents("b").Contains("d"));
            dg1.AddDependency("b", "d");
            Assert.AreEqual(dg1.Size, 5);
            Assert.IsTrue(dg1.GetDependees("d").Contains("b"));
            Assert.IsTrue(dg1.GetDependents("b").Contains("d"));
            dg1.RemoveDependency("b", "d");

            // (Dependents set doesn't exist)
            Assert.IsFalse(dg1.GetDependees("c").Contains("e"));
            Assert.AreEqual(dg1.GetDependents("e").Count(), 0);
            dg1.AddDependency("e", "c");
            Assert.IsTrue(dg1.GetDependees("c").Contains("e"));
            Assert.IsTrue(dg1.GetDependents("e").Contains("c"));
            Assert.AreEqual(dg1.GetDependents("e").Count(), 1);
            dg1.RemoveDependency("e", "c");

            // (Dependees set doesn't exist)
            Assert.AreEqual(dg1.GetDependees("a").Count(), 0);
            Assert.IsFalse(dg1.GetDependents("c").Contains("a"));
            dg1.AddDependency("c", "a");
            Assert.IsTrue(dg1.GetDependees("a").Contains("c"));
            Assert.IsTrue(dg1.GetDependents("c").Contains("a"));
            Assert.AreEqual(dg1.GetDependees("a").Count(), 1);
            dg1.RemoveDependency("c", "a");

            // (Neither set exists)
            Assert.AreEqual(dg1.GetDependents("t").Count(), 0);
            Assert.AreEqual(dg1.GetDependees("u").Count(), 0);
            dg1.AddDependency("t", "u");
            Assert.IsTrue(dg1.GetDependents("t").Contains("u"));
            Assert.IsTrue(dg1.GetDependees("u").Contains("t"));
            dg1.RemoveDependency("t","u");
            dg1.RemoveDependency("a", "b");
            dg1.RemoveDependency("b", "c");
            dg1.RemoveDependency("c", "d");
            dg1.RemoveDependency("d", "e");

            // Tests RemoveDependency
            dg1.AddDependency("x", "y");
            dg1.AddDependency("y", "z");
            Assert.AreEqual(dg1.Size, 2);
            Assert.IsTrue(dg1.GetDependents("y").Contains("z"));
            Assert.IsTrue(dg1.GetDependees("z").Contains("y"));
            dg1.RemoveDependency("y", "z");
            Assert.AreEqual(dg1.Size, 1);
            Assert.IsFalse(dg1.GetDependents("y").Contains("z"));
            Assert.IsFalse(dg1.GetDependees("z").Contains("y"));
            dg1.RemoveDependency("x", "y");
            Assert.AreEqual(dg1.Size, 0);

            // Tests ReplaceDependents
            dg1.AddDependency("a", "b");
            dg1.AddDependency("a", "c");
            dg1.AddDependency("a", "d");
            dg1.AddDependency("a", "e");
            dg1.AddDependency("f", "g");
            dg1.AddDependency("f", "i");
            dg1.AddDependency("f", "k");
            dg1.AddDependency("f", "m");
            // (Replaces "a" dependents with "f" dependents)
            dg1.ReplaceDependents("a", dg1.GetDependents("f"));
            Assert.IsFalse(dg1.GetDependents("a").Contains("b"));
            Assert.IsFalse(dg1.GetDependents("a").Contains("c"));
            Assert.IsFalse(dg1.GetDependents("a").Contains("d"));
            Assert.IsFalse(dg1.GetDependents("a").Contains("e"));
            Assert.IsTrue(dg1.GetDependents("a").Contains("g"));
            Assert.IsTrue(dg1.GetDependents("a").Contains("i"));
            Assert.IsTrue(dg1.GetDependents("a").Contains("k"));
            Assert.IsTrue(dg1.GetDependents("a").Contains("m"));
            // (Replaces "b" dependents (none) with "a" dependents)
            Assert.AreEqual(dg1.GetDependents("b").Count(), 0);
            dg1.ReplaceDependents("b", dg1.GetDependents("a"));
            Assert.AreEqual(dg1.GetDependents("b").Count(), 4);
            dg1.RemoveDependency("a", "b");
            dg1.RemoveDependency("a", "c");
            dg1.RemoveDependency("a", "d");
            dg1.RemoveDependency("a", "e");
            dg1.RemoveDependency("f", "g");
            dg1.RemoveDependency("f", "i");
            dg1.RemoveDependency("f", "k");
            dg1.RemoveDependency("f", "m");

            // Tests ReplaceDependees
            dg1.AddDependency("b", "a");
            dg1.AddDependency("c", "a");
            dg1.AddDependency("d", "a");
            dg1.AddDependency("e", "a");
            dg1.AddDependency("g", "f");
            dg1.AddDependency("h", "f");
            dg1.AddDependency("i", "f");
            dg1.AddDependency("j", "f");
            // (Replaces "a" dependees with "f" dependees)
            dg1.ReplaceDependees("a", dg1.GetDependees("f"));
            Assert.IsFalse(dg1.GetDependees("a").Contains("b"));
            Assert.IsFalse(dg1.GetDependees("a").Contains("c"));
            Assert.IsFalse(dg1.GetDependees("a").Contains("d"));
            Assert.IsFalse(dg1.GetDependees("a").Contains("e"));
            Assert.IsTrue(dg1.GetDependees("a").Contains("g"));
            Assert.IsTrue(dg1.GetDependees("a").Contains("h"));
            Assert.IsTrue(dg1.GetDependees("a").Contains("i"));
            Assert.IsTrue(dg1.GetDependees("a").Contains("j"));
            // (Replaces "b" dependees (none) with "a" dependees)
            dg1.ReplaceDependees("b", dg1.GetDependees("a"));
            Assert.AreEqual(dg1.GetDependees("a").Count(), 4);
            dg1.RemoveDependency("b", "a");
            dg1.RemoveDependency("c", "a");
            dg1.RemoveDependency("d", "a");
            dg1.RemoveDependency("e", "a");
            dg1.RemoveDependency("g", "f");
            dg1.RemoveDependency("h", "f");
            dg1.RemoveDependency("i", "f");
            dg1.RemoveDependency("j", "f");
        }


        /// <summary>
        /// Tests that the dependees(s) size method works correctly
        /// when the dependees size is greater than 0
        /// </summary>
        [TestMethod()]
        public void dependeesSizeTest()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("c", "b");
            dg1.AddDependency("d", "e");

            Assert.AreEqual(dg1["b"], 2);
        }


        /// <summary>
        /// Tests that the dependees(s) size method works correctly
        /// when the dependees size is 0
        /// </summary>
        [TestMethod()]
        public void emptyDependeesSizeTest()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.AreEqual(dg1["a"], 0);
        }


        /// <summary>
        /// Tests that the HasDependents(s) method works correctly
        /// when there are dependents
        /// </summary>
        [TestMethod()]
        public void hasDependentsTest()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.IsTrue(dg1.HasDependents("a"));
        }


        /// <summary>
        /// Tests that the HasDependents(s) method works correctly
        /// when there are no dependents
        /// </summary>
        [TestMethod()]
        public void notHasDependentsTest()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.IsFalse(dg1.HasDependents("d"));
        }


        /// <summary>
        /// Tests that the HasDependees(s) method works correctly
        /// when there are dependees
        /// </summary>
        [TestMethod()]
        public void hasDependeesTest()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.IsTrue(dg1.HasDependees("b"));
        }


        /// <summary>
        /// Tests that the HasDependees(s) method works correctly
        /// when there are no dependees
        /// </summary>
        [TestMethod()]
        public void notHasDependeesTest()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.IsFalse(dg1.HasDependees("a"));
        }


        /// <summary>
        /// Tests that the AddDependency(s,t) method works correctly
        /// when a duplicate dependency is added
        /// </summary>
        [TestMethod()]
        public void addDuplicateDependency()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.AreEqual(dg1.Size, 3);

            dg1.AddDependency("b", "c");

            Assert.AreEqual(dg1.Size, 3);
        }


        /// <summary>
        /// Tests that the AddDependency(s,t) method works correctly
        /// when there's a list of dependees for t but not a list of 
        /// dependents for s
        /// </summary>
        [TestMethod()]
        public void dependeesNotDependentsList()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");
            
            Assert.IsFalse(dg1.HasDependents("d"));

            dg1.AddDependency("d", "b");

            Assert.IsTrue(dg1.HasDependents("d"));
        }


        /// <summary>
        /// Tests that the AddDependency(s,t) method works correctly
        /// when there's a list of dependents for s but not a list of 
        /// dependees for t
        /// </summary>
        [TestMethod()]
        public void dependentsNotDependeesList()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");

            Assert.IsFalse(dg1.HasDependees("b"));

            dg1.AddDependency("c", "b");

            Assert.IsTrue(dg1.HasDependees("b"));
        }


        /// <summary>
        /// Tests that the AddDependency(s,t) method works correctly
        /// when adding a new Dependency to an empty DependencyGraph
        /// </summary>
        [TestMethod()]
        public void emptyNewDependency()
        {
            DependencyGraph dg1 = new DependencyGraph();

            dg1.AddDependency("a", "b");

            Assert.AreEqual(1, dg1.GetDependents("a").Count());
            Assert.AreEqual(1, dg1.GetDependees("b").Count());
        }


        /// <summary>
        /// Tests that the AddDependency(s,t) method works correctly
        /// when adding a new Dependency to a non-empty DependencyGraph
        /// </summary>
        [TestMethod()]
        public void notEmptyNewDependency()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");
            dg1.AddDependency("f", "g");
            Assert.AreEqual(1, dg1.GetDependents("f").Count());
            Assert.AreEqual(1, dg1.GetDependees("g").Count());
        }


        /// <summary>
        /// Tests that the AddDependency(s,t) method works correctly
        /// in all cases of adding new dependencies to a DependencyGraph
        /// </summary>
        [TestMethod()]
        public void allCasesNewDependency()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("c", "d");
            dg1.AddDependency("d", "e");

            // Already existing sets
            Assert.AreEqual(dg1.GetDependees("e").Count(), 1);
            Assert.AreEqual(dg1.GetDependents("b").Count(), 1);
            dg1.AddDependency("b", "e");

            // Already existing set duplicate
            Assert.AreEqual(dg1.Size, 5);
            dg1.AddDependency("b", "e");
            Assert.AreEqual(dg1.Size, 5);

            // New dependents set
            Assert.IsFalse(dg1.HasDependents("e"));
            dg1.AddDependency("e", "b");
            Assert.IsTrue(dg1.HasDependents("e"));

            // New dependees set
            Assert.IsFalse(dg1.HasDependees("a"));
            dg1.AddDependency("d", "a");
            Assert.IsTrue(dg1.HasDependees("a"));

            // Both new sets
            dg1.AddDependency("f", "g");
        }


        /// <summary>
        /// Tests that the RemoveDependency(s,t) method works correctly
        /// when removing a dependency of two new cells
        /// </summary>
        [TestMethod()]
        public void removeNewCells()
        {
            DependencyGraph dg1 = new DependencyGraph();

            Assert.AreEqual(dg1.Size, 0);

            dg1.RemoveDependency("a", "b");

            Assert.AreEqual(dg1.Size, 0);
        }


        /// <summary>
        /// Tests that the ReplaceDependees(s, newDependees) method works correctly
        /// when attempting to replace the dependees of a cell with no dependees
        /// </summary>
        [TestMethod()]
        public void replaceNoDependees()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("a", "b");
            dg1.AddDependency("c", "b");
            dg1.AddDependency("d", "b");

            dg1.ReplaceDependees("a", dg1.GetDependees("b"));

            Assert.AreEqual(dg1.GetDependees("a").Count(), 3);
        }


        /// <summary>
        /// Tests that the ReplaceDependents(s, newDependents) method works correctly
        /// when attempting to replace the dependents of a cell with no dependents
        /// </summary>
        [TestMethod()]
        public void replaceNoDependents()
        {
            DependencyGraph dg1 = new DependencyGraph();
            dg1.AddDependency("b", "a");
            dg1.AddDependency("b", "c");
            dg1.AddDependency("b", "d");

            dg1.ReplaceDependents("a", dg1.GetDependents("b"));

            Assert.AreEqual(dg1.GetDependents("a").Count(), 3);
        }
    }
}
