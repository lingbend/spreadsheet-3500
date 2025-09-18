// Skeleton implementation written by Joe Zachary for CS 3500, September 2013
// Version 1.1 - Joe Zachary
//   (Fixed error in comment for RemoveDependency)
// Version 1.2 - Daniel Kopta Fall 2018
//   (Clarified meaning of dependent and dependee)
//   (Clarified names in solution/project structure)
// Version 1.3 - H. James de St. Germain Fall 2024
// Version 1.4 - Benjamin Lingwall Fall 2025 (Fleshed out skeleton code).

namespace DependencyGraph;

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
    ///     The DependencyDict stores pairs (<see cref="DependencyGraph"/> for more details) as
    ///     <see cref="Node"/> representing strings and their associated relationships.
    ///     2 HashSets and 2 Dictionaries, allow quick lookup and modification.
    ///   </para>
    ///   <para>
    ///     The class contains add, remove, contains, list dependee and dependent, as well as get size methods.
    ///   </para>
    /// </summary>
    private class DependencyDict
    {
        /// <summary>
        ///   Variable stores Nodes representing a string and its relations to other strings
        /// </summary>
        private Dictionary<string, Node> _nodes = new Dictionary<string, Node>();
        
        /// <summary>
        ///   Variable stores the number of pairs
        /// </summary>
        private int _size;

        /// <summary>
        ///   This method takes a dependee string and dependent and stores the relation as <see cref="Node"/>s.
        ///   New Node objects are added as needed.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <param name="dependent"> string corresponding to dependent </param>
        public void Add(string dependee, string dependent)
        {
            _nodes.TryAdd(dependee, new Node(dependee));
            _nodes.TryAdd(dependent, new Node(dependent));

            if (_nodes[dependee].CreateRelation(dependee, dependent) |
                _nodes[dependent].CreateRelation(dependee, dependent))
            {
                _size++;
            }
        }

        /// <summary>
        ///   This method takes a dependee string and checks if it has a <see cref="Node"/>.
        ///   If it has one, it checks if it has any dependees.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <returns> a boolean of whether dependee was found </returns>
        public bool ContainsDependee(string dependee)
        {
            if (_nodes.TryGetValue(dependee, out Node? value))
            {
                return value.GetDependents().Count > 0;
            }

            return false;
        }

        /// <summary>
        ///   This method takes a dependee=nt string and checks if it has a <see cref="Node"/>.
        ///   If it has one, it checks if it has any dependents.
        /// </summary>
        /// <param name="dependent"> string corresponding to dependent </param>
        /// <returns> a boolean of whether dependent was found </returns>
        public bool ContainsDependent(string dependent)
        {
            if (_nodes.TryGetValue(dependent, out Node? value))
            {
                return value.GetDependees().Count > 0;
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
            if (_nodes.TryGetValue(dependent, out Node? value))
            {
                return new List<string>(value.GetDependees());
            }

            return new List<string>();
        }
        
        /// <summary>
        ///   This method takes a dependee string and returns all dependents.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <returns> a list of strings of dependees if any </returns>
        public List<string> Dependents(string dependee)
        {
            
            if (_nodes.TryGetValue(dependee, out Node? value))
            {
                return new List<string>(value.GetDependents());
            }

            return new List<string>();
        }

        /// <summary>
        ///   This method returns the number of ordered pairs stored.
        /// </summary>
        /// <returns> the int of ordered pairs stored. </returns>
        public int GetSize()
        {
            return _size;
        }

        
        /// <summary>
        ///   This method removes the ordered pair from all <see cref="Node"/> objects for the dependee and dependent.
        /// </summary>
        /// <param name="dependee"> string corresponding to dependee </param>
        /// <param name="dependent"> string corresponding to dependee </param>
        public void RemovePair(string dependee, string dependent)
        {
            if (_nodes.TryGetValue(dependee, out Node? value))
            {
                if (value.DeleteRelation(dependee, dependent))
                {
                    _size--;
                }
            }
            if (_nodes.TryGetValue(dependent, out Node? value2))
            {
                value2.DeleteRelation(dependee, dependent);
            }
        }

        /// <summary>
        ///   <para>
        ///     The Node class stores each dependent string and its relationships (dependent and dependees) in HashSets.
        ///   </para>
        ///   <para>
        ///     The class contains GetDependees, GetDependents, CreateRelation, DeleteRelation,
        ///     as well as Equals and GetHashCode Overrides.
        ///   </para>
        /// </summary>
        private class Node
        {
            /// <summary>
            ///   Variable stores strings of dependees of identity string.
            /// </summary>
            private HashSet<string> _stringDependees = new HashSet<string>();
            
            /// <summary>
            ///   Variable stores strings of dependents of identity string.
            /// </summary>
            private HashSet<string> _stringDependents = new HashSet<string>();
            
            /// <summary>
            ///   Variable stores identity string.
            /// </summary>
            private string _identity;

            /// <summary>
            ///   This constructor stores the Node's identity.
            /// </summary>
            /// <param name="identity"> string corresponding to the node </param>
            public Node(string identity)
            {
                _identity = identity;
            }

            /// <summary>
            ///   This method returns the Node's dependees.
            /// </summary>
            /// <returns> a HashSet of strings of dependees</returns>
            public HashSet<String> GetDependees()
            {
                return _stringDependees;
            }
            
            /// <returns> a list of strings of dependees if any </returns>
            /// <summary>
            ///   This method returns the Node's dependents.
            /// </summary>
            /// <returns> a HashSet of strings of dependents</returns>
            public HashSet<string> GetDependents()
            {
                return _stringDependents;
            }
            
            /// <summary>
            ///   This method adds the relationship between the dependee and dependent to private variables if it does
            ///   not already exist. Detects intelligently whether the Node is the dependent or dependee.
            /// </summary>
            /// <param name="dependee"> string corresponding to dependee </param>
            /// <param name="dependent"> string corresponding to dependent </param>
            /// <returns> a boolean of whether the relation was added or not </returns>
            public bool CreateRelation(string dependee, string dependent)
            {
                if (dependee == _identity && !_stringDependents.Contains(dependent))
                {
                    if (_stringDependents.Add(dependent))
                    {
                        return true;
                    }
                }
                else if (dependent == _identity && !_stringDependees.Contains(dependee))
                {
                    if (_stringDependees.Add(dependee))
                    {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>
            ///   This method deletes the relationship between the dependee and dependent in private variables if it
            ///   already exists. Detects intelligently whether the Node is the dependent or dependee.
            /// </summary>
            /// <param name="dependee"> string corresponding to dependee </param>
            /// <param name="dependent"> string corresponding to dependent </param>
            /// <returns> a boolean of whether the relation was added or not </returns>
            public bool DeleteRelation(string dependee, string dependent)
            {
                if (dependee == _identity && _stringDependents.Contains(dependent))
                {
                    if (_stringDependents.Remove(dependent))
                    {
                        return true;
                    }
                }
                else if (dependent == _identity && _stringDependees.Contains(dependee))
                {
                    if (_stringDependees.Remove(dependee))
                    {
                        return true;
                    }
                }
                return false;
            }

            /// <summary>
            ///   This method overrides the default Equals. Checks if the object is a Node and if they have the same
            ///   identity.
            /// </summary>
            /// <param name="obj"> The object being compared to this </param>
            /// <returns> a boolean of whether the objects are "equal" </returns>
            public override bool Equals(object? obj)
            {
                if (obj == null)
                {
                    return false;
                }
                if (obj.GetType() != typeof(Node))
                {
                    return false;
                }
                if (((Node)obj)._identity == _identity)
                {
                    return true;
                }
                return false;
            }

            /// <summary>
            ///   This method overrides the default GetHashCode. Returns the HashCode of the string identity.
            /// </summary>
            /// <returns> a HashCode of the identity string </returns>
            public override int GetHashCode()
            {
                return _identity.GetHashCode();
            }
        }
        
    }
}