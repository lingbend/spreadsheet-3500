// <copyright file="Spreadsheet.cs" company="UofU-CS3500">
// Copyright (c) 2024 UofU-CS3500. All rights reserved.
// </copyright>

// Written by Joe Zachary for CS 3500, September 2013
// Update by Profs Kopta, de St. Germain, Martin, Fall 2021, Fall 2024, Fall 2025
//     - Updated return types
//     - Updated documentation
// Skeleton code filled in by Benjamin Lingwall, Fall 2025

using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Spreadsheets;

using Formula;
using DependencyGraph;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Serialization)]
[JsonSerializable(typeof(Spreadsheet)), JsonSerializable(typeof(Spreadsheet.Cell))]
internal partial class SpreadsheetSerializerContext : JsonSerializerContext
{
}

/// <summary>
/// <para>
///   Thrown to indicate that a read or write attempt has failed with
///   an expected error message informing the user of what went wrong.
/// </para>
/// </summary>
public class SpreadsheetReadWriteException : Exception
{
    /// <summary>
    ///   <para>
    ///     Creates the exception with a message defining what went wrong.
    ///   </para>
    /// </summary>
    /// <param name="msg"> An informative message to the user. </param>
    public SpreadsheetReadWriteException( string msg )
        : base( msg )
    {
    }
}

/// <summary>
///   <para>
///     Thrown to indicate that a change to a cell will cause a circular dependency.
///   </para>
/// </summary>
public class CircularException : Exception
{
}

/// <summary>
///   <para>
///     Thrown to indicate that a name parameter was invalid.
///   </para>
/// </summary>
public class InvalidNameException : Exception
{
}

/// <summary>
///   <para>
///     A Spreadsheet object represents the state of a simple spreadsheet.  A
///     spreadsheet represents an infinite number of named cells.
///   </para>
/// <para>
///     Valid Cell Names: A string is a valid cell name if and only if it is one or
///     more letters followed by one or more numbers, e.g., A5, BC27.
/// </para>
/// <para>
///    Cell names are case-insensitive, so "x1" and "X1" are the same cell name.
///    Your code should normalize (uppercased) any stored name but accept either.
/// </para>
/// <para>
///     A spreadsheet represents a cell corresponding to every possible cell name.  (This
///     means that a spreadsheet contains an infinite number of cells.)  In addition to
///     a name, each cell has a contents and a value.  The distinction is important.
/// </para>
/// <para>
///     The <b>contents</b> of a cell can be (1) a string, (2) a double, or (3) a Formula.
///     If the contents of a cell is set to the empty string, the cell is considered empty.
/// </para>
/// <para>
///     By analogy, the contents of a cell in Excel is what is displayed on
///     the editing line when the cell is selected.
/// </para>
/// <para>
///     In a new spreadsheet, the contents of every cell is the empty string. Note:
///     this is by definition (it is IMPLIED, not stored).
/// </para>
/// <para>
///     The <b>value</b> of a cell can be (1) a string, (2) a double, or (3) a FormulaError.
///     (By analogy, the value of an Excel cell is what is displayed in that cell's position
///     in the grid.) We are not concerned with cell values yet, only with their contents,
///     but for context:
/// </para>
/// <list type="number">
///   <item>If a cell's contents is a string, its value is that string.</item>
///   <item>If a cell's contents is a double, its value is that double.</item>
///   <item>
///     <para>
///       If a cell's contents is a Formula, its value is either a double or a FormulaError,
///       as reported by the Evaluate method of the Formula class.  For this assignment,
///       you are not dealing with values yet.
///     </para>
///   </item>
/// </list>
/// <para>
///     Spreadsheets are never allowed to contain a combination of Formulas that establish
///     a circular dependency.  A circular dependency exists when a cell depends on itself,
///     either directly or indirectly.
///     For example, suppose that A1 contains B1*2, B1 contains C1*2, and C1 contains A1*2.
///     A1 depends on B1, which depends on C1, which depends on A1.  That's a circular
///     dependency.
/// </para>
/// </summary>
public class Spreadsheet
{

    /// <summary>
    ///   This variable stores each <see cref="Cell"/> object, addressed by its string name
    /// </summary>

    [JsonInclude]
    internal Dictionary<string, Cell> Cells = new Dictionary<string, Cell>();
    
    /// <summary>
    ///   This variable stores the dependency relationships between <see cref="Cell"/>s in a DependencyGraph
    /// </summary>
    private readonly DependencyGraph _dependencies = new DependencyGraph();
    
    /// <summary>
    ///   This variable stores any temporary <see cref="Formula"/> pairs for circular dependency checking
    /// </summary>
    private (string, object)? _newFormulaPair;

    /// <summary>
    /// True if this spreadsheet has been changed since it was
    /// created or saved (whichever happened most recently),
    /// False otherwise.
    /// </summary>
    [JsonIgnore]
    public bool Changed { get; private set; } = false;

    // public long _updateTime = 0;
    // public long _jsonTime = 0;

    public Spreadsheet(){}
    
    /// <summary>
    /// Constructs a spreadsheet using the saved data in the file referred to by
    /// the given filename.
    /// <see cref="Save(string)"/>
    /// </summary>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   Thrown if the file can not be loaded into a spreadsheet for any reason
    /// </exception>
    /// <param name="filename">The path to the file containing the spreadsheet to load</param>
    public Spreadsheet(string filename)
    {
        ValidateFileTypeIsJson(filename);

        Dictionary<string, Cell> newCells;
        try
        {
            using (FileStream file = File.Open(filename, FileMode.Open))
            {
                // Stopwatch timer = Stopwatch.StartNew();
                newCells = JsonSerializer.Deserialize<Spreadsheet>(file).Cells;
                // timer.Stop();
                // _jsonTime += timer.ElapsedMilliseconds;
            }

            foreach (string cellName in newCells.Keys)
            {
                SetContentsOfCell(cellName, newCells[cellName].StringForm);
            }

        }
        catch (Exception ex)
        {
            throw new SpreadsheetReadWriteException(ex.Message);
        }
        finally
        {
            Changed = false;
        }
    }
    
    private void ValidateFileTypeIsJson(string fileName)
    {
        if (Regex.IsMatch(fileName, @"^.*\.json$"))
        {
            return;
        }
        throw new SpreadsheetReadWriteException("Cannot open invalid file type");
    }

    private void ValidateFileName(string fileName)
    {
        if (Regex.IsMatch(fileName, @"^[^\.]*(?:\.json)?$"))
        {
            return;
        }
        throw new SpreadsheetReadWriteException("Invalid file name");
    }

    private string AddFileExtension(string fileName)
    {
        if (Regex.IsMatch(fileName, @"^[^\.]*\.json$"))
        {
            return fileName;
        }

        return $"{fileName}.json";
    }

    /// <summary>
    ///   Provides a copy of the normalized names of all the <see cref="Cell"/>s in the <see cref="Spreadsheet"/>
    ///   that contain information (i.e., non-empty cells).
    /// </summary>
    /// <returns>
    /// 
    ///   A set of the names of all the non-empty cells in the spreadsheet.
    /// </returns>
    public ISet<string> GetNamesOfAllNonemptyCells()
    {
        return new HashSet<string>(Cells.Keys);
    }

    /// <summary>
    /// Saves this spreadsheet to a file
    /// </summary>
    /// <param name="filename"> The name (with path) of the file to save to.</param>
    /// <exception cref="SpreadsheetReadWriteException">
    ///   If there are any problems opening, writing, or closing the file,
    ///   the method should throw a SpreadsheetReadWriteException with an
    ///   explanatory message.
    /// </exception>
    public void Save( string filename )
    {
        ValidateFileName(filename);
        try
        {
            string json = JsonSerializer.Serialize(this, SpreadsheetSerializerContext.Default.Spreadsheet);  
            File.WriteAllText(AddFileExtension(filename), json);
            Changed = false;
        }
        catch (Exception ex)
        {
            throw new SpreadsheetReadWriteException(ex.Message);
        }
    }

    /// <summary>
    ///   <para>
    ///     Return the value of the named cell.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   Returns the value (as opposed to the contents) of the named cell.  The return
    ///   value should be either a string, a double, or a CS3500.Formula.FormulaError.
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object GetCellValue( string name )
    {
        name = NormalizeName(name);
        if (Cells.TryGetValue(name, out Cell cell))
        {
            return cell.Value;
        }
        else if (CheckCellNameValidity(name))
        {
            return string.Empty;
        }

        throw new InvalidNameException();
    }
    
    /// <summary>
    ///   <para>
    ///     Return the value of the named cell, as defined by
    ///     <see cref="GetCellValue(string)"/>.
    ///   </para>
    /// </summary>
    /// <param name="name"> The cell in question. </param>
    /// <returns>
    ///   <see cref="GetCellValue(string)"/>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///   If the provided name is invalid, throws an InvalidNameException.
    /// </exception>
    public object this[string name]
    {
        get { return GetCellValue(name); }
    }
    
    /// <summary>
    ///   Returns the contents (as opposed to the value) of the named <see cref="Cell"/>.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   Thrown if the name is invalid.
    /// </exception>
    ///
    /// <param name="name">The name of the spreadsheet <see cref="Cell"/> to query. </param>
    /// <returns>
    ///   The contents as either a string, a double, or a Formula.
    ///   See the <see cref="Spreadsheet"/> class header summary.
    /// </returns>
    public object GetCellContents(string name)
    {
        name = NormalizeName(name);
        if (!CheckCellNameValidity(name))
        {
            throw new InvalidNameException();
        }
        else if (Cells.TryGetValue(name, out Cell? value))
        {
            return value.Contents;
        }
        else
        {
            return string.Empty;
        }
    }

    /// <summary>
    ///   <para>
    ///     Set the contents of the named cell to be the provided string
    ///     which will either represent (1) a string, (2) a number, or
    ///     (3) a formula (based on the prepended '=' character).
    ///   </para>
    ///   <para>
    ///     Rules of parsing the input string:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///       <para>
    ///         If 'content' parses as a double, the contents of the named
    ///         cell becomes that double.
    ///       </para>
    ///     </item>
    ///     <item>
    ///         If the string does not begin with an '=', the contents of the
    ///         named cell becomes 'content'.
    ///     </item>
    ///     <item>
    ///       <para>
    ///         If 'content' begins with the character '=', an attempt is made
    ///         to parse the remainder of content into a Formula f using the Formula
    ///         constructor.  There are then three possibilities:
    ///       </para>
    ///       <list type="number">
    ///         <item>
    ///           If the remainder of content cannot be parsed into a Formula, a
    ///           CS3500.Formula.FormulaFormatException is thrown.
    ///         </item>
    ///         <item>
    ///           Otherwise, if changing the contents of the named cell to be f
    ///           would cause a circular dependency, a CircularException is thrown,
    ///           and no change is made to the spreadsheet.
    ///         </item>
    ///         <item>
    ///           Otherwise, the contents of the named cell becomes f.
    ///         </item>
    ///       </list>
    ///     </item>
    ///   </list>
    /// </summary>
    /// <returns>
    ///   <para>
    ///     The method returns a list consisting of the name plus the names
    ///     of all other cells whose value depends, directly or indirectly,
    ///     on the named cell. The order of the list should be any order
    ///     such that if cells are re-evaluated in that order, their dependencies
    ///     are satisfied by the time they are evaluated.
    ///   </para>
    ///   <example>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list {A1, B1, C1} is returned.
    ///   </example>
    /// </returns>
    /// <exception cref="InvalidNameException">
    ///     If name is invalid, throws an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///     If a formula would result in a circular dependency, throws CircularException.
    /// </exception>
    public IList<string> SetContentsOfCell( string name, string content)
    {
        IList<string> dependencies;
        name = NormalizeName(name);
        if (!CheckCellNameValidity(name))
        {
            throw new InvalidNameException();
        }
        // Stopwatch timer = Stopwatch.StartNew();
        if (double.TryParse(content, out double num))
        {
            dependencies = SetCellContents(name, num);
        }
        else if (content.StartsWith('='))
        {
            dependencies = SetCellContents(name, new Formula(content.Substring(1)));
            UpdateCells(dependencies);
        }
        else
        { 
            dependencies = SetCellContents(name, content);
        }
        // timer.Stop();
        // _updateTime += timer.ElapsedMilliseconds;
        
        Changed = true;
        return dependencies;
    }

    /// <summary>
    ///  Set the contents of the named <see cref="Cell"/> to the given number.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    ///
    /// <param name="name"> The name of the <see cref="Cell"/>. </param>
    /// <param name="number"> The new contents of the <see cref="Cell"/>. </param>
    /// <returns>
    ///   <para>
    ///     This method returns an ordered list consisting of the passed in name
    ///     followed by the names of all other cells whose value depends, directly
    ///     or indirectly, on the named cell.
    ///   </para>
    ///   <para>
    ///     The order must correspond to a valid dependency ordering for recomputing
    ///     all the cells, i.e., if you re-evaluate each cell in the order of the list,
    ///     the overall spreadsheet will be correctly updated.
    ///   </para>
    ///   <para>
    ///     For example, if name is A1, B1 contains A1*2, and C1 contains B1+A1, the
    ///     list [A1, B1, C1] is returned, i.e., A1 was changed, so then A1 must be
    ///     evaluated, followed by B1, followed by C1.
    ///   </para>
    /// </returns>
    private IList<string> SetCellContents(string name, double number)
    {
        Cells[name] = new Cell(number, number);
        if (_dependencies.HasDependees(name))
        {
            _dependencies.ReplaceDependees(name, []);
        }
        // SetCellContentsInner(name, number);
        if (_dependencies.HasDependents(name))
        {
            return new List<string>(GetCellsToRecalculate(name));
        }
        return [name];
    }

    /// <summary>
    ///   The contents of the named <see cref="Cell"/> becomes the given text.
    /// </summary>
    ///
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <param name="name"> The name of the <see cref="Cell"/>. </param>
    /// <param name="text"> The new contents of the <see cref="Cell"/>. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, string text)
    {
        if (text.Length == 0)
        {
            Cells.Remove(name);
        }
        else
        {
            Cells[name] = new Cell(text, text); 
        }
        if (_dependencies.HasDependees(name))
        {
            _dependencies.ReplaceDependees(name, []);
        }
        
        // SetCellContentsInner(name, text);
        if (_dependencies.HasDependents(name))
        {
            return new List<string>(GetCellsToRecalculate(name));
        }
        return [name];
    }

    /// <summary>
    ///   Set the contents of the named <see cref="Cell"/> to the given formula.
    /// </summary>
    /// <exception cref="InvalidNameException">
    ///   If the name is invalid, throw an InvalidNameException.
    /// </exception>
    /// <exception cref="CircularException">
    ///   <para>
    ///     If changing the contents of the named <see cref="Cell"/> to be the formula would
    ///     cause a circular dependency, throw a <see cref="CircularException"/>, and no
    ///     change is made to the spreadsheet.
    ///   </para>
    /// </exception>
    /// <param name="name"> The name of the <see cref="Cell"/>. </param>
    /// <param name="formula"> The new contents of the <see cref="Cell"/>. </param>
    /// <returns>
    ///   The same list as defined in <see cref="SetCellContents(string, double)"/>.
    /// </returns>
    private IList<string> SetCellContents(string name, Formula formula)
    {
        
        _newFormulaPair = (name, formula);
        IList<string> dependents = new List<string>(GetCellsToRecalculate(name));
        Cells[name] = new Cell(formula, string.Empty);
        _dependencies.ReplaceDependees(name, formula.GetVariables());
        
        // SetCellContentsInner(name, formula);
        _newFormulaPair = null;
        return dependents;
    }

    /// <summary>
    ///   Helper function for <see cref="SetCellContents(string, double)"/>,
    ///   <see cref="SetCellContents(string, string)"/>, and <see cref="SetCellContents(string, Formula)"/>.
    ///   This function handles saving the Cell object in the Dictionary <see cref="Cells"/>, updating dependencies
    ///   in <see cref="_dependencies"/>, and deleting empty string references in _cells.
    /// </summary>
    /// <param name="name">The name of the cell address</param>
    /// <param name="obj">The contents to put in the cell address</param>
    private void SetCellContentsInner(string name, object obj)
    {
        Type T = obj.GetType();
        if (T == typeof(string))
        {
            if ((string)obj == string.Empty)
            {
                Cells.Remove(name);
            }
            else
            {
                Cells[name] = new Cell(obj, obj); 
            }
        }
        else if (T == typeof(double))
        {
            Cells[name] = new Cell(obj, obj);
        }
        
        if (T == typeof(Formula))
        {
            Cells[name] = new Cell(obj, string.Empty);
            _dependencies.ReplaceDependees(name, ((Formula) obj).GetVariables());
        }
        else if (_dependencies.HasDependees(name))
        {
            _dependencies.ReplaceDependees(name, []);
        }
    }

    /// <summary>
    ///   Checks that a name is valid (letters followed by numbers) using RegEx.
    /// </summary>
    /// <param name="name">The name of the cell's address</param>
    /// <returns>A boolean indicating whether the name is valid or not</returns>
    private bool CheckCellNameValidity(string name)
    {
        return Regex.IsMatch(name, @"[A-z]+\d+$");
    }

    /// <summary>
    ///   Returns a name string in uppercase.
    /// </summary>
    /// <param name="name">The name of the cell's address</param>
    /// <returns>The cell address name, capitalized, as a string</returns>
    private string NormalizeName(string name)
    {
        return name.ToUpper();
    }

    /// <summary>
    ///   Returns an enumeration, without duplicates, of the names of all cells whose
    ///   values depend directly on the value of the named cell.
    /// </summary>
    /// <param name="name"> This <b>MUST</b> be a valid name.  </param>
    /// <returns>
    ///   <para>
    ///     Returns an enumeration, without duplicates, of the names of all cells
    ///     that contain formulas containing name.
    ///   </para>
    ///   <para>For example, suppose that: </para>
    ///   <list type="bullet">
    ///      <item>A1 contains 3</item>
    ///      <item>B1 contains the formula A1 * A1</item>
    ///      <item>C1 contains the formula B1 + A1</item>
    ///      <item>D1 contains the formula B1 - C1</item>
    ///   </list>
    ///   <para> The direct dependents of A1 are B1 and C1. </para>
    /// </returns>
    private IEnumerable<string> GetDirectDependents(string name)
    {
        HashSet<string> directDependents = new HashSet<string>();
        
        if (_dependencies.HasDependents(name))
        {
            directDependents.UnionWith(_dependencies.GetDependents(name)); 
        }
        
        // if a Formula was just changed/added make sure to check the new relations, instead of old:
        if (_newFormulaPair is not null && ((Formula) _newFormulaPair?.Item2!).GetVariables().Contains(name))
        {
            directDependents.Add(_newFormulaPair?.Item1!);
        }

        return directDependents;
    }

    /// <summary>
    ///   <para>
    ///     This method is implemented for you, but makes use of your GetDirectDependents.
    ///   </para>
    ///   <para>
    ///     Returns an enumeration of the names of all cells whose values must
    ///     be recalculated, assuming that the contents of the cell referred
    ///     to by name has changed.  The cell names are enumerated in an order
    ///     in which the calculations should be done.
    ///   </para>
    ///   <exception cref="CircularException">
    ///     If the cell referred to by name is involved in a circular dependency,
    ///     throws a CircularException.
    ///   </exception>
    ///   <para>
    ///     For example, suppose that:
    ///   </para>
    ///   <list type="number">
    ///     <item>
    ///       A1 contains 5
    ///     </item>
    ///     <item>
    ///       B1 contains the formula A1 + 2.
    ///     </item>
    ///     <item>
    ///       C1 contains the formula A1 + B1.
    ///     </item>
    ///     <item>
    ///       D1 contains the formula A1 * 7.
    ///     </item>
    ///     <item>
    ///       E1 contains 15
    ///     </item>
    ///   </list>
    ///   <para>
    ///     If A1 has changed, then A1, B1, C1, and D1 must be recalculated,
    ///     and they must be recalculated in an order which has A1 first, and B1 before C1
    ///     (there are multiple such valid orders).
    ///     The method will produce one of those enumerations.
    ///   </para>
    ///   <para>
    ///      PLEASE NOTE THAT THIS METHOD DEPENDS ON THE METHOD GetDirectDependents.
    ///      IT WON'T WORK UNTIL GetDirectDependents IS IMPLEMENTED CORRECTLY.
    ///   </para>
    /// </summary>
    /// <param name="name"> The name of the cell.  Requires that name be a valid cell name.</param>
    /// <returns>
    ///    Returns an enumeration of the names of all cells whose values must
    ///    be recalculated.
    /// </returns>
    private IEnumerable<string> GetCellsToRecalculate(string name)
    {
        OrderedDictionary<string, bool> changed = new(1);
        Visit(name, name, changed);
        return changed.Keys;
    }

    /// <summary>
    ///   Helper method for GetCellsToRecalculate. Recursively builds a list of dependents in order such that dependees
    ///   are always before dependents, using a depth-first search pattern. A cell that was changed is the first in the
    ///   list.
    /// </summary>
    /// <param name="start">The cell that was changed originally</param>
    /// <param name="name">The current cell that is being checked for dependents</param>
    /// <param name="visited">a list of which string addresses have already been checked</param>
    /// <param name="changed">a linked list of cells that will be changed by the start cell, in order</param>
    /// <exception cref="CircularException">If the first cell is one of its own dependencies, this indicates a circular
    ///   dependency and a CircularException is thrown.    
    /// </exception>
    private void Visit(string start, string name, OrderedDictionary<string, bool> changed)
    {
        changed.TryAdd(name, true);
        
        foreach (string n in GetDirectDependents(name))
        {
            // if one of the first cell's eventual dependents is itself, throw a CircularException
            if (n.Equals(start))
            {
                throw new CircularException();
            }
            else if (!changed.ContainsKey(n))
            {
                // depth first recursive call
                Visit(start, n, changed);
            }
        }
    }

    private void UpdateCells(IEnumerable<string> cellNames)
    {
        foreach (string cellName in cellNames)
        {
            UpdateCell(cellName);
        }
    }

    private void UpdateCell(string cellName)
    {
        if (!Cells.TryGetValue(cellName, out Cell oldCell))
        {
            return;
        }
        if (oldCell.Contents.GetType() == typeof(Formula))
        {
            Cells[cellName] = new Cell(oldCell.Contents, ((Formula) oldCell.Contents).Evaluate(CellLookup));
        }
        else
        {
            Cells[cellName] = new Cell(oldCell.Contents, oldCell.Contents);
        }
    }
    
    private double CellLookup(string cellName)
    {
        if (!Cells.TryGetValue(cellName, out Cell cell))
        {
            throw new ArgumentException("No valid value found (found string)");
        }
        else if (cell.Contents.GetType() == typeof(double))
        {
            return (double) cell.Contents;
        }
        else if (cell.Contents.GetType() == typeof(Formula))
        {
            object result = ((Formula) cell.Contents).Evaluate(CellLookup);
            
            if (result.GetType() == typeof(double))
            {
                return (double)result;
            }
        }
        throw new ArgumentException("No valid value found (found string)");
    }

    /// <summary>
    ///   This class represents an individual cell. It stores the contents as a generic object property.
    /// </summary>
    [JsonConverter(typeof(CellJsonConverter))]
    internal class Cell
    {
        /// <summary>
        ///   This property stores the contents of the cell as an object with a public getter and setter.
        /// </summary>
        [JsonIgnore]
        public object Contents
        {
            get;
        }

        
        [JsonIgnore]
        public object Value
        {
            get;
        }

        [JsonInclude]
        internal string StringForm;
        
        /// <summary>
        ///   Cell class Constructor. Stores object passed in Contents property. See <see cref="Cell"/> class summary.
        /// </summary>
        /// <param name="contents"></param>
        internal Cell(object contents, object value)
        {
            Contents = contents;
            Value = value;
            if (contents?.GetType() != typeof(Formula))
            {
                StringForm = contents?.ToString() ?? string.Empty;
            }
            else
            {
                StringForm = $"={contents}";
            }
            
        }
        
        public Cell(){}
        
        internal class CellJsonConverter : JsonConverter<Cell>
        {
            public override Cell Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions _)
            {
                using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
                {
                    return new Cell(doc.RootElement.GetProperty("StringForm").ToString(), null);
                }
            }
        
            public override void Write(Utf8JsonWriter writer, Cell cell, JsonSerializerOptions _)
            {
                writer.WriteStartObject();
                writer.WritePropertyName("StringForm");
                writer.WriteStringValue(cell.StringForm);
                writer.WriteEndObject();
            }
        }
    }
}

