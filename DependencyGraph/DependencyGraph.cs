// Skeleton implementation written by Joe Zachary for CS 3500, September 2013.
// Version 1.1 (Fixed error in comment for RemoveDependency.)
// Version 1.2 - Daniel Kopta 
// (Clarified meaning of dependent and dependee.)
// (Clarified names in solution/project structure.)

namespace SpreadsheetUtilities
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
    /// Using adjacency lists to represent the dependent (forward) and dependee (backward) relationships, 
    /// this library class models relationships between cells and the correct order in which to evaluate 
    /// them for my Spreadsheet program.
    /// 
    /// </summary>


    /// <summary>
    /// (s1,t1) is an ordered pair of strings
    /// t1 depends on s1; s1 must be evaluated before t1
    /// 
    /// A DependencyGraph can be modeled as a set of ordered pairs of strings.  Two ordered pairs
    /// (s1,t1) and (s2,t2) are considered equal if and only if s1 equals s2 and t1 equals t2.
    /// Recall that sets never contain duplicates.  If an attempt is made to add an element to a 
    /// set, and the element is already in the set, the set remains unchanged.
    /// 
    /// Given a DependencyGraph DG:
    /// 
    ///    (1) If s is a string, the set of all strings t such that (s,t) is in DG is called dependents(s).
    ///        (The set of things that depend on s)    
    ///        
    ///    (2) If s is a string, the set of all strings t such that (t,s) is in DG is called dependees(s).
    ///        (The set of things that s depends on) 
    //
    // For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}
    //     dependents("a") = {"b", "c"}
    //     dependents("b") = {"d"}
    //     dependents("c") = {}
    //     dependents("d") = {"d"}
    //     dependees("a") = {}
    //     dependees("b") = {"a"}
    //     dependees("c") = {"a"}
    //     dependees("d") = {"b", "d"}
    /// </summary>
    public class DependencyGraph
    {
        private int size;
        // Dependent and dependee adjacency lists to represent the DependencyGraph
        private Dictionary<string, HashSet<string>> dependents;
        private Dictionary<string, HashSet<string>> dependees;





        /// <summary>
        /// Creates an empty DependencyGraph.
        /// </summary>
        public DependencyGraph()
        {
            size = 0;
            dependents = new Dictionary<string, HashSet<string>>();
            dependees = new Dictionary<string, HashSet<string>>();
        }





        /// <summary>
        /// The number of ordered pairs in the DependencyGraph.
        /// </summary>
        public int Size
        {
            get { return size; }
        }





        /// <summary>
        /// The size of dependees(dependent).
        /// This property is an example of an indexer.  If dg is a DependencyGraph, you would
        /// invoke it like this:
        /// dg["a"]
        /// It should return the size of dependees("a")
        /// </summary>
        public int this[string dependent]
        {
            get {
                return GetDependees(dependent).Count();
            }
        }





        /// <summary>
        /// Reports whether dependents(dependee) is non-empty.
        /// </summary>
        public bool HasDependents(string dependee)
        {
            bool result = false;
            if (dependents.ContainsKey(dependee))
            {
                result = dependents[dependee].Count > 0;
            }
            return result;
        }





        /// <summary>
        /// Reports whether dependees(dependent) is non-empty.
        /// </summary>
        public bool HasDependees(string dependent)
        {
            bool result = false;
            if (dependees.ContainsKey(dependent))
            {
                result = dependees[dependent].Count > 0;
            }
            return result;
        }





        /// <summary>
        /// Enumerates dependents(dependee).
        /// </summary>
        public IEnumerable<string> GetDependents(string dependee)
        {
            IEnumerable<string> result;
            if (dependents.ContainsKey(dependee))
            {
                result = dependents[dependee];
            }
            else
            {
                Console.WriteLine("This value has no dependents.");
                dependents.Add(dependee, new HashSet<string>() { });
                result = dependents[dependee];
                dependents.Remove(dependee);
            }
            return result;
        }





        /// <summary>
        /// Enumerates dependees(dependent).
        /// </summary>
        public IEnumerable<string> GetDependees(string dependent)
        {
            IEnumerable<string> result;
            if (dependees.ContainsKey(dependent))
            {
                result = dependees[dependent];
            }
            else
            {
                Console.WriteLine("This value has no dependees.");
                dependees.Add(dependent, new HashSet<string>() { });
                result = dependees[dependent];
                dependees.Remove(dependent);
            }
            return result;
        }





        /// <summary>
        /// <para>Adds the ordered pair (dependee,dependent), if it doesn't exist</para>
        /// 
        /// <para>This should be thought of as:</para>   
        /// 
        ///   dependent depends on dependee
        ///
        /// </summary>
        /// <param name="dependee"> Dependee must be evaluated first. Dependent depends on dependee </param>
        /// <param name="dependent"> Dependent cannot be evaluated until dependee is </param>
        public void AddDependency(string dependee, string dependent)
        {
            // Sets already exist
            if (dependees.ContainsKey(dependent) && dependents.ContainsKey(dependee))
            {
                if (!dependees[dependent].Contains(dependee) && !dependents[dependee].Contains(dependent))
                {
                    dependees[dependent].Add(dependee);
                    dependents[dependee].Add(dependent);
                    size++;
                }else
                {
                    Console.WriteLine("Dependency already exists.");
                }
            }
            // Dependents set doesn't already exist
            else if(dependees.ContainsKey(dependent) && !dependents.ContainsKey(dependee))
            {
                if (!dependees[dependent].Contains(dependee))
                {
                    dependees[dependent].Add(dependee);
                    dependents.Add(dependee, new HashSet<string>() { dependent });
                    size++;
                }
            }
            // Dependees set doesn't already exist
            else if(!dependees.ContainsKey(dependent) && dependents.ContainsKey(dependee))
            {
                if (!dependents[dependee].Contains(dependent))
                {
                    dependents[dependee].Add(dependent);
                    dependees.Add(dependent, new HashSet<string>() { dependee });
                    size++;
                }
            }
            // Both sets don't already exist
            else
            {
                dependees.Add(dependent, new HashSet<string>() { dependee });
                dependents.Add(dependee, new HashSet<string>() { dependent });
                size++;
            }
        }





        /// <summary>
        /// Removes the ordered pair (dependee,dependent), if it exists
        /// </summary>
        /// <param name="dependee"> Dependee must be evaluated first. Dependent depends on dependee </param>
        /// <param name="dependent"> Dependent cannot be evaluated until dependee is </param>
        public void RemoveDependency(string dependee, string dependent)
        {
            // Remove the dependee (dependee before dependent) if it exists
            if (dependees.ContainsKey(dependent) && dependents.ContainsKey(dependee))
            {
                if (dependees[dependent].Contains(dependee) && dependents[dependee].Contains(dependent))
                {
                    dependees[dependent].Remove(dependee);
                    dependents[dependee].Remove(dependent);
                    size--;
                }
                else
                {
                    Console.WriteLine("Dependency doesn't exist.");
                }
            }
            else
            {
                Console.WriteLine("Dependency doesn't exist.");
            }
        }





        /// <summary>
        /// Removes all existing ordered pairs of the form (dependee,dependent).  Then, for each
        /// newDependent in newDependents, adds the ordered pair (dependee,newDependent).
        /// </summary>
        public void ReplaceDependents(string dependee, IEnumerable<string> newDependents)
        {
            // Dependents of dependee exist
            if (dependents.ContainsKey(dependee))
            {
                foreach (string dependent in dependents[dependee])
                {
                    // Remove old dependents of dependee
                    RemoveDependency(dependee, dependent);
                }

                foreach (string newDependent in newDependents)
                {
                    // Add new dependents of dependee
                    AddDependency(dependee, newDependent);
                }
            }
            // Dependents of dependee don't exist
            else
            {
                foreach (string newDependent in newDependents)
                {
                    // Add new dependents of dependee
                    AddDependency(dependee, newDependent);
                }
            }
        }





        /// <summary>
        /// Removes all existing ordered pairs of the form (dependee,dependent).  Then, for each 
        /// newDependee in newDependees, adds the ordered pair (newDependee,dependent).
        /// </summary>
        public void ReplaceDependees(string dependent, IEnumerable<string> newDependees)
        {
            // Dependees of dependent exist
            if (dependees.ContainsKey(dependent))
            {
                foreach (string dependee in dependees[dependent])
                {
                    // Remove old dependees of dependent
                    RemoveDependency(dependee, dependent);
                }

                foreach (string newDependee in newDependees)
                {
                    // Add new dependees of dependent
                    AddDependency(newDependee, dependent);
                }
            }
            // Dependees of dependent don't exist
            else
            {
                foreach (string newDependee in newDependees)
                {
                    // Add new dependees of dependent
                    AddDependency(newDependee, dependent);
                }
            }
        }
    }
}
