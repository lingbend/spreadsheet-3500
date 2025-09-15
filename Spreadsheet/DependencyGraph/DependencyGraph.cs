// Skeleton implementation written by Joe Zachary for CS 3500, September 2013
// Version 1.1 - Joe Zachary
//   (Fixed error in comment for RemoveDependency)
// Version 1.2 - Daniel Kopta Fall 2018
//   (Clarified meaning of dependent and dependee)
//   (Clarified names in solution/project structure)
// Version 1.3 - H. James de St. Germain Fall 2024

namespace DependencyGraph;
using System.Reflection;

/// <summary>
///   <para>
///     (s1,t1) is an ordered pair of strings, meaning t1 depends on s1.
///     (in other words: s1 must be evaluated before t1.)
///   </para>
///   <para>
///     A DependencyGraph can be modeled as a set of ordered pairs of strings.
///     Two ordered pairs (s1,t1) and (s2,t2) are considered equal if and only
///     if s1 equals s2 and t1 equals t2.
///   </para>
///   <remarks>
///     Recall that sets never contain duplicates.
///     If an attempt is made to add an element to a set, and the element is already
///     in the set, the set remains unchanged.
///   </remarks>
///   <para>
///     Given a DependencyGraph DG:
///   </para>
///   <list type="number">
///     <item>
///       If s is a string, the set of all strings t such that (s,t) is in DG is called dependents(s).
///       (The set of things that depend on s.)
///     </item>
///     <item>
///       If s is a string, the set of all strings t such that (t,s) is in DG is called dependees(s).
///       (The set of things that s depends on.)
///     </item>
///   </list>
///   <para>
///      For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}.
///   </para>
///   <code>
///     dependents("a") = {"b", "c"}
///     dependents("b") = {"d"}
///     dependents("c") = {}
///     dependents("d") = {"d"}
///     dependees("a")  = {}
///     dependees("b")  = {"a"}
///     dependees("c")  = {"a"}
///     dependees("d")  = {"b", "d"}
///   </code>
/// </summary>
public class DependencyGraph
{

    private DependencyDict _pairs = new DependencyDict();
    
    /// <summary>
    ///   Initializes a new instance of the <see cref="DependencyGraph"/> class.
    ///   The initial DependencyGraph is empty.
    /// </summary>
    public DependencyGraph()
    {
    }

    /// <summary>
    /// The number of ordered pairs in the DependencyGraph. Uses GetSize method from <see cref="DependencyDict"/> pairs.
    /// </summary>
    public int Size
    {
        get { return _pairs.GetSize(); }
    }

    /// <summary>
    ///   Reports whether the given node has dependents (i.e., other nodes depend on it).
    ///   Uses ContainsDependee method from <see cref="DependencyDict"/> pairs
    /// </summary>
    /// <param name="nodeName"> The name of the node.</param>
    /// <returns> true if the node has dependents. </returns>
    public bool HasDependents(string nodeName)
    {
        return _pairs.ContainsDependee(nodeName);
    }

    /// <summary>
    ///   Reports whether the given node has dependees (i.e., depends on one or more other nodes).
    ///   Uses ContainsDependent method from <see cref="DependencyDict"/> pairs
    /// </summary>
    /// <returns> true if the node has dependees.</returns>
    /// <param name="nodeName">The name of the node.</param>
    public bool HasDependees(string nodeName)
    {
        return _pairs.ContainsDependent(nodeName);
    }

    /// <summary>
    ///   <para>
    ///     Returns the dependents of the node with the given name.
    ///     Uses Dependents method from <see cref="DependencyDict"/> pairs
    ///   </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependents of nodeName. </returns>
    public IEnumerable<string> GetDependents(string nodeName)
    {
        return _pairs.Dependents(nodeName);
    }

    /// <summary>
    ///   <para>
    ///     Returns the dependees of the node with the given name.
    ///     Uses Dependees method from <see cref="DependencyDict"/> pairs
    ///   </para>
    /// </summary>
    /// <param name="nodeName"> The node we are looking at.</param>
    /// <returns> The dependees of nodeName. </returns>
    public IEnumerable<string> GetDependees(string nodeName)
    {
        return _pairs.Dependees(nodeName);
    }

    /// <summary>
    /// <para>
    ///   Adds the ordered pair (dependee, dependent), if it doesn't exist.</para>
    ///   Uses Add method from <see cref="DependencyDict"/> pairs
    /// <para>
    ///   This can be thought of as: dependee must be evaluated before dependent
    /// </para>
    /// </summary>
    /// <param name="dependee"> the name of the node that must be evaluated first</param>
    /// <param name="dependent"> the name of the node that cannot be evaluated until after dependee</param>
    public void AddDependency(string dependee, string dependent)
    {
        _pairs.Add(dependee, dependent);
    }

    /// <summary>
    ///   <para>
    ///     Removes the ordered pair (dependee, dependent), if it exists.
    ///     Uses RemovePair method from <see cref="DependencyDict"/> pairs
    ///   </para>
    /// </summary>
    /// <param name="dependee"> The name of the node that must be evaluated first</param>
    /// <param name="dependent"> The name of the node that cannot be evaluated until after dependee</param>
    public void RemoveDependency(string dependee, string dependent)
    {
        _pairs.RemovePair(dependee, dependent);
    }

    /// <summary>
    ///   Removes all existing ordered pairs of the form (nodeName, *).  Then, for each
    ///   t in newDependents, adds the ordered pair (nodeName, t).
    ///   Uses RemovePair, Dependents, and Add methods from <see cref="DependencyDict"/> pairs
    /// </summary>
    /// <param name="nodeName"> The name of the node whose dependents are being replaced </param>
    /// <param name="newDependents"> The new dependents for nodeName</param>
    public void ReplaceDependents(string nodeName, IEnumerable<string> newDependents)
    {
        List<string> oldDependents = _pairs.Dependents(nodeName);
        foreach (string dependent in oldDependents)
        {
            _pairs.RemovePair(nodeName, dependent);
        }

        foreach (string dependent in newDependents)
        {
            _pairs.Add(nodeName, dependent);
        }
    }

    /// <summary>
    ///   <para>
    ///     Removes all existing ordered pairs of the form (*, nodeName).  Then, for each
    ///     t in newDependees, adds the ordered pair (t, nodeName).
    ///     Uses RemovePair, Dependees, and Add methods from <see cref="DependencyDict"/> pairs
    ///   </para>
    /// </summary>
    /// <param name="nodeName"> The name of the node who's dependees are being replaced</param>
    /// <param name="newDependees"> The new dependees for nodeName</param>
    public void ReplaceDependees(string nodeName, IEnumerable<string> newDependees)
    {
        List<string> oldDependees = _pairs.Dependees(nodeName);
        foreach (string dependee in oldDependees)
        {
            _pairs.RemovePair(dependee, nodeName);
        }

        foreach (string dependee in newDependees)
        {
            _pairs.Add(dependee, nodeName);
        }
    }

    
    /// <summary>
    ///   <para>
    ///     The DependencyDict stores pairs (<see cref="DependencyGraph"/> for more details) as tuples of strings in
    ///     2 HashSets and 2 Dictionaries, allow quick lookup and modification.
    ///   </para>
    ///   <para>
    ///     The class contains add, remove, contains, list dependee and dependent, as well as get size methods.
    ///   </para>
    /// </summary>
    private class DependencyDict
    {
        /// <summary>
        ///   Variable stores tuples of strings with the first as the dependee and second as dependent
        /// </summary>
        private HashSet<(string, string)> _dependeeToEnt = new HashSet<(string, string)>();
        
        /// <summary>
        ///   Variable stores tuples of strings with the first as the dependent and second as dependee
        /// </summary>
        private HashSet<(string, string)> _dependentToEe = new HashSet<(string, string)>();
        
        /// <summary>
        ///   Variable stores dependee strings as keys with number of dependents as int value
        /// </summary>
        private Dictionary<string, int> _dependees = new Dictionary<string, int>();
        
        /// <summary>
        ///   Variable stores dependent strings as keys with number of dependents as int value
        /// </summary>
        private Dictionary<string, int> _dependents = new Dictionary<string, int>();

        /// <summary>
        ///   Empty constructor. Nothing else needed here.
        /// </summary>
        public DependencyDict() {}

        /// <summary>
        ///   This method takes a dependee string and dependent and adds the pair to all 4 private variables.
        ///   Increments dependee to dependent count and vice versa.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <param name="dependent"> string corresponding to dependent </param>
        public void Add(string dependee, string dependent)
        {
            _dependeeToEnt.Add((dependee, dependent));
            _dependentToEe.Add((dependent, dependee));
            if (_dependees.ContainsKey(dependee))
            {
                _dependees[dependee] += 1;
            }
            else
            {
                _dependees.Add(dependee, 1);
            }

            if (_dependents.ContainsKey(dependent))
            {
                _dependents[dependent] += 1;
            }
            else
            {
                _dependents.Add(dependent, 1);
            }
        }

        /// <summary>
        ///   This method takes a dependee string and checks if it exists using _dependees.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <returns> a boolean of whether dependee was found </returns>
        public bool ContainsDependee(string dependee)
        {
            if (this._dependees.ContainsKey(dependee))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        ///   This method takes a dependent string and checks if it exists using _dependent.
        /// </summary>
        /// <param name="dependent"> string corresponding to dependent </param>
        /// <returns> a boolean of whether dependent was found </returns>
        public bool ContainsDependent(string dependent)
        {
            if (this._dependents.ContainsKey(dependent))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        ///   This method takes a dependent string and returns all dependees.
        /// </summary>
        /// <param name="dependent"> string corresponding to dependent </param>
        /// <returns> a list of strings of dependees if any </returns>
        public List<string> Dependees(string dependent)
        {
            List<string> dependees = new List<string>();

            if (this._dependents.ContainsKey(dependent))
            {
                int numDependees = this._dependents[dependent];
                foreach ((string, string) pair in this._dependeeToEnt)
                {
                    if (pair.Item2 == dependent)
                    {
                        numDependees -= 1;
                        dependees.Add(pair.Item1);
                    }

                    if (numDependees == 0)
                    {
                        break;
                    }
                }
            }
            return dependees;
        }
        
        /// <summary>
        ///   This method takes a dependee string and returns all dependents.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <returns> a list of strings of dependees if any </returns>
        public List<string> Dependents(string dependee)
        {
            List<string> dependents = new List<string>();

            if (this._dependees.ContainsKey(dependee))
            {
                int numDependees = this._dependees[dependee];
                foreach ((string, string) pair in this._dependeeToEnt)
                {
                    if (pair.Item1 == dependee)
                    {
                        numDependees -= 1;
                        dependents.Add(pair.Item2);
                    }

                    if (numDependees == 0)
                    {
                        break;
                    }
                }
            }
            return dependents;
        }

        /// <summary>
        ///   This method returns the number of ordered pairs stored.
        /// </summary>
        /// <returns> the int of ordered pairs stored. </returns>
        public int GetSize()
        {
            return this._dependeeToEnt.Count;
        }

        
        /// <summary>
        ///   This method removes the ordered pair from all private variables.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <param name="dependent"> string corresponding to dependee </param>
        public void RemovePair(string dependee, string dependent)
        {
            if (this._dependees.ContainsKey(dependee) && this._dependents.ContainsKey(dependent)
                && this._dependeeToEnt.Contains((dependee, dependent)))
            {
                this._dependeeToEnt.Remove((dependee, dependent));
                this._dependentToEe.Remove((dependent, dependee));
                this._dependees[dependee] -= 1;
                if (this._dependees[dependee] <= 0)
                {
                    this._dependees.Remove(dependee);
                }
                this._dependents[dependent] -= 1;
                if (this._dependents[dependent] <= 0)
                {
                    this._dependents.Remove(dependent);
                }
            }
        }
    }
}