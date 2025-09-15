namespace DependencyGraphTests;

using DependencyGraph;

/// <summary>
///   This is a test class for DependencyGraphTest and is intended
///   to contain all DependencyGraphTest Unit Tests
/// </summary>
[TestClass]
public class DependencyGraphTests
{
  /// <summary>
  ///   TODO:  Explain carefully what this code tests.
  ///          Also, update in-line comments as appropriate.
  /// </summary>
  [TestMethod]
  [Timeout( 2000 )]  // 2 second run time limit
  public void StressTest()
  {
    DependencyGraph dg = new();

    // A bunch of strings to use
    const int SIZE = 200;
    string[] letters = new string[SIZE];
    for ( int i = 0; i < SIZE; i++ )
    {
      letters[i] = string.Empty + ( (char) ( 'a' + i ) );
    }

    // The correct answers
    HashSet<string>[] dependents = new HashSet<string>[SIZE];
    HashSet<string>[] dependees = new HashSet<string>[SIZE];
    for ( int i = 0; i < SIZE; i++ )
    {
      dependents[i] = [];
      dependees[i] = [];
    }

    // Add a bunch of dependencies
    for ( int i = 0; i < SIZE; i++ )
    {
      for ( int j = i + 1; j < SIZE; j++ )
      {
        dg.AddDependency( letters[i], letters[j] );
        dependents[i].Add( letters[j] );
        dependees[j].Add( letters[i] );
      }
    }

    // Remove a bunch of dependencies
    for ( int i = 0; i < SIZE; i++ )
    {
      for ( int j = i + 4; j < SIZE; j += 4 )
      {
        dg.RemoveDependency( letters[i], letters[j] );
        dependents[i].Remove( letters[j] );
        dependees[j].Remove( letters[i] );
      }
    }

    // Add some back
    for ( int i = 0; i < SIZE; i++ )
    {
      for ( int j = i + 1; j < SIZE; j += 2 )
      {
        dg.AddDependency( letters[i], letters[j] );
        dependents[i].Add( letters[j] );
        dependees[j].Add( letters[i] );
      }
    }

    // Remove some more
    for ( int i = 0; i < SIZE; i += 2 )
    {
      for ( int j = i + 3; j < SIZE; j += 3 )
      {
        dg.RemoveDependency( letters[i], letters[j] );
        dependents[i].Remove( letters[j] );
        dependees[j].Remove( letters[i] );
      }
    }

    // Make sure everything is right
    for ( int i = 0; i < SIZE; i++ )
    {
      Assert.IsTrue( dependents[i].SetEquals( new HashSet<string>( dg.GetDependents( letters[i] ) ) ) );
      Assert.IsTrue( dependees[i].SetEquals( new HashSet<string>( dg.GetDependees( letters[i] ) ) ) );
    }
  }

  [TestMethod]
  public void DependencyGraphConstructor_NullInput_Valid()
  {
    _ = new DependencyGraph();
  }

  [TestMethod]
  public void DependencyGraphSize_EmptyGraph_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    Assert.AreEqual(0, testGraph.Size);
  }

  [TestMethod]
  public void DependencyGraphSize_FilledGraph_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent2");

    Assert.AreEqual(2, testGraph.Size);
  }
  
  // See other method-specific tests for specific size increment and decrement tests

  [TestMethod]
  public void DependencyGraphSize_FilledGraphToEmpty_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent2");
    testGraph.RemoveDependency("dependee", "dependent");
    testGraph.RemoveDependency("dependee2", "dependent2");

    Assert.AreEqual(0, testGraph.Size);
  }

  [TestMethod]
  public void DependencyGraphHasDependents_EmptyGraph_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();

    Assert.IsFalse(testGraph.HasDependents("dependee"));
  }

  [TestMethod]
  public void DependencyGraphHasDependents_FilledGraphNoDependents_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee2", "dependee");

    Assert.IsFalse(testGraph.HasDependents("dependee"));
  }

  [TestMethod]
  public void DependencyGraphHasDependents_FilledGraphMixed_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependee");
    
    Assert.IsTrue(testGraph.HasDependents("dependee"));
  }

  [TestMethod]
  public void DependencyGraphHasDependents_FilledGraphManyDependents_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee", "dependent2");
    testGraph.AddDependency("dependee", "dependent3");
    
    Assert.IsTrue(testGraph.HasDependents("dependee"));
  }

  [TestMethod]
  public void DependencyGraphHasDependents_SingleElementGraph_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    
    Assert.IsTrue(testGraph.HasDependents("dependee"));
  }
  
  [TestMethod]
  public void DependencyGraphHasDependees_EmptyGraph_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();

    Assert.IsFalse(testGraph.HasDependees("dependent"));
  }

  [TestMethod]
  public void DependencyGraphHasDependees_FilledGraphNoDependees_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependent", "dependent2");

    Assert.IsFalse(testGraph.HasDependees("dependent"));
  }

  [TestMethod]
  public void DependencyGraphHasDependees_FilledGraphMixed_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependent", "dependent2");
    testGraph.AddDependency("dependee", "dependent");

    Assert.IsTrue(testGraph.HasDependees("dependent"));
  }

  [TestMethod]
  public void DependencyGraphHasDependees_FilledGraphManyDependees_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee2", "dependent");
    testGraph.AddDependency("dependee", "dependent");

    Assert.IsTrue(testGraph.HasDependees("dependent"));
  }

  [TestMethod]
  public void DependencyGraphHasDependees_SingleElementGraph_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");

    Assert.IsTrue(testGraph.HasDependees("dependent"));
  }
  
  [TestMethod]
  public void DependencyGraphGetDependents_ReturnsIEnumerableOfStrings_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent2");

    Object result = testGraph.GetDependents("dependee");
    
    Assert.IsInstanceOfType<IEnumerable<string>>(result);
  }

  // Also tests normal AddDependency case and empty graph case
  [TestMethod]
  public void DependencyGraphGetDependents_SingleDependent_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent2");

    IEnumerable<string> result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependent", result);
  }

  [TestMethod]
  public void DependencyGraphGetDependents_MultipleDependents_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee", "dependent2");

    IEnumerable<string> result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(2, result);
    Assert.Contains<string>("dependent", result);
    Assert.Contains<string>("dependent2", result);

  }

  [TestMethod]
  public void DependencyGraphGetDependents_NoDependents_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee2", "dependent");
    testGraph.AddDependency("dependee2", "dependee");

    IEnumerable<string> result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(0, result);
  }
  
  [TestMethod]
  public void DependencyGraphGetDependents_SingleGraphElement_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");

    IEnumerable<string> result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependent", result);
  }

  [TestMethod]
  public void DependencyGraphGetDependents_NoGraphElements_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();

    IEnumerable<string> result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(0, result);
  }
  
  
  
  [TestMethod]
  public void DependencyGraphGetDependees_ReturnsIEnumerableOfStrings_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent2");

    Object result = testGraph.GetDependees("dependent");
    
    Assert.IsInstanceOfType<IEnumerable<string>>(result);
  }

  // Also tests normal AddDependency case and empty graph case
  [TestMethod]
  public void DependencyGraphGetDependees_SingleDependee_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent2");

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);
  }

  [TestMethod]
  public void DependencyGraphGetDependees_MultipleDependees_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee2", "dependent");

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(2, result);
    Assert.Contains<string>("dependee", result);
    Assert.Contains<string>("dependee2", result);
  }

  [TestMethod]
  public void DependencyGraphGetDependees_NoDependees_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependent", "dependee");
    testGraph.AddDependency("dependee2", "dependent2");

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(0, result);
  }

  [TestMethod]
  public void DependencyGraphGetDependees_SingleGraphElement_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);
  }

  [TestMethod]
  public void DependencyGraphGetDependees_NoGraphElements_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    Assert.HasCount(0, result);
  }

  [TestMethod]
  public void DependencyGraphAddDependency_AddDuplicate_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.AddDependency("dependee", "dependent");


    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);

    result = testGraph.GetDependents("dependee");

    Assert.HasCount(1, result);
    Assert.Contains<string>("dependent", result);
  }

  [TestMethod]
  public void DependencyGraphAddDependency_DependeeAndDependentExistInOtherPairs_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent2");
    testGraph.AddDependency("dependee2", "dependent");
    testGraph.AddDependency("dependee", "dependent");


    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(2, result);
    Assert.Contains<string>("dependee", result);
    Assert.Contains<string>("dependee2", result);

    result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(2, result);
    Assert.Contains<string>("dependent", result);
    Assert.Contains<string>("dependent2", result);

  }
  
  [TestMethod]
  public void DependencyGraphAddDependency_DependeeAndDependentExistBackwards_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependent", "dependee");
    testGraph.AddDependency("dependee", "dependent");
    
    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);
    
    result = testGraph.GetDependees("dependee");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependent", result);

    result = testGraph.GetDependents("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);
    
    result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependent", result);
  }

  [TestMethod]
  public void DependencyGraphAddDependencySize_AddingIncrementsSize_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    
    testGraph.AddDependency("dependee", "dependent2");
    Assert.AreEqual(1, testGraph.Size);
  }

  [TestMethod]
  public void DependencyGraphAddDependencySize_DuplicateAdding_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    Assert.AreEqual(0, testGraph.Size);
    
    testGraph.AddDependency("dependee", "dependent2");
    Assert.AreEqual(1, testGraph.Size);
    
    testGraph.AddDependency("dependee", "dependent2");
    Assert.AreEqual(1, testGraph.Size);
  }
  
  
  [TestMethod]
  public void DependencyGraphRemoveDependency_NormalRemove_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent");
    testGraph.RemoveDependency("dependee", "dependent");

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    Assert.HasCount(0, result);

    result = testGraph.GetDependents("dependee");
    Assert.HasCount(0, result);
  }
  
  [TestMethod]
  public void DependencyGraphRemoveDependency_RemoveNonExistent_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.RemoveDependency("dependee", "dependent");

    IEnumerable<string> result = testGraph.GetDependees("dependent");
    Assert.HasCount(0, result);

    result = testGraph.GetDependents("dependee");
    Assert.HasCount(0, result);
  }

  [TestMethod]
  public void DependencyGraphRemoveDependency_DependeeAndDependentExistInOtherPairs_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependee", "dependent2");
    testGraph.AddDependency("dependee2", "dependent");
    testGraph.RemoveDependency("dependee", "dependent");


    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee2", result);

    result = testGraph.GetDependents("dependee");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependent2", result);
  }
  
  [TestMethod]
  public void DependencyGraphRemoveDependency_DependeeAndDependentExistBackwards_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    testGraph.AddDependency("dependent", "dependee");
    testGraph.RemoveDependency("dependee", "dependent");
    
    IEnumerable<string> result = testGraph.GetDependees("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);

    result = testGraph.GetDependents("dependent");
    
    Assert.HasCount(1, result);
    Assert.Contains<string>("dependee", result);
  }

  [TestMethod]
  public void DependencyGraphRemoveDependencySize_RemovingDecrementsSize_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    
    testGraph.AddDependency("dependee", "dependent2");
    testGraph.RemoveDependency("dependee", "dependent2");
    Assert.AreEqual(0, testGraph.Size);

  }

  [TestMethod]
  public void DependencyGraphRemoveDependencySize_DuplicateRemoving_Valid()
  {
    DependencyGraph testGraph = new DependencyGraph();
    
    testGraph.AddDependency("dependee", "dependent2");
    testGraph.RemoveDependency("dependee", "dependent2");
    testGraph.RemoveDependency("dependee", "dependent2");
    Assert.AreEqual(0, testGraph.Size);
  }

  [TestMethod]
  public void DependencyGraphReplaceDependencies_EmptyGraph_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependencies_SingleReplacement_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependencies_MultipleReplacement_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependencies_EmptyInputList_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependenciesSize_MoreDependencies_Valid()
  {
    
  }
  
  [TestMethod]
  public void DependencyGraphReplaceDependenciesSize_LessDependencies_Valid()
  {
    
  }
  
  [TestMethod]
  public void DependencyGraphReplaceDependenciesSize_SameNumberDependencies_Valid()
  {
    
  }
  
  
  [TestMethod]
  public void DependencyGraphReplaceDependees_EmptyGraph_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependees_SingleReplacement_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependees_MultipleReplacement_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependees_EmptyInputList_Valid()
  {
    
  }

  [TestMethod]
  public void DependencyGraphReplaceDependees_MoreDependees_Valid()
  {
    
  }
  
  [TestMethod]
  public void DependencyGraphReplaceDependees_LessDependees_Valid()
  {
    
  }
  
  [TestMethod]
  public void DependencyGraphReplaceDependeesSize_SameNumberDependees_Valid()
  {
    
  }
}