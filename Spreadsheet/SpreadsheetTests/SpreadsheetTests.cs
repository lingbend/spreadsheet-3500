using System.Diagnostics;
using System.Text.Json;
using Spreadsheets;

namespace SpreadsheetTests;

[TestClass]
public sealed class SpreadsheetTests
{
    
    // Constructor tests
    [TestMethod]
    public void SpreadsheetCircularException_Constructor_Valid()
    {
        _ = new CircularException();
    }

    [TestMethod]
    public void SpreadsheetInvalidNameException_Constructor_Valid()
    {
        _ = new InvalidNameException();
    }
    
    // File loading constructor is tested implicitly later
    [TestMethod]
    public void SpreadsheetClass_DefaultConstructor_Valid()
    {
        _ = new Spreadsheet();
    }
    
    [TestMethod]
    public void SpreadsheetSpreadsheetReadWriteException_Constructor_Valid()
    {
        _ = new SpreadsheetReadWriteException("placeholder");
    }
    
    // GetNamesOfAllNonemptyCells tests
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsISetOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        object result = sheet.GetNamesOfAllNonemptyCells();
        Assert.IsInstanceOfType(result, typeof(ISet<string>));
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsEmptySetNewSheet_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.IsEmpty(result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsEmptySetEmptiedSheet_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "placeholder");
        sheet.SetContentsOfCell("B2", "6.89");
        sheet.SetContentsOfCell("C3", "=1+1");
        
        sheet.SetContentsOfCell("A1", string.Empty);
        sheet.SetContentsOfCell("B2", string.Empty);
        sheet.SetContentsOfCell("C3", string.Empty);
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledAddressString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("A1", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledAddressDouble_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("B2", "6.89");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("B2", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledAddressFormula_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("C3", "=1+1");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("C3", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledMultipleAddresses_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "placeholder");
        sheet.SetContentsOfCell("B2", "placeholder2");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(2, result);
        Assert.Contains("A1", result);
        Assert.Contains("B2", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledDuplicateContents_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "placeholder");
        sheet.SetContentsOfCell("B2", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(2, result);
        Assert.Contains("A1", result);
        Assert.Contains("B2", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsBoundaryCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A0", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("A0", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsLowercase_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("a1", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("A1", result);
    }
    
    // tests GetCellContents
    [TestMethod]
    public void SpreadsheetGetCellContents_GetString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "placeholder");
        
        object result = sheet.GetCellContents("A1");
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual("placeholder", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_GetDouble_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1",  "1.99");
        
        object result = sheet.GetCellContents("A1");
        Assert.IsInstanceOfType(result, typeof(double));
        Assert.AreEqual(1.99, (double) result, 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_GetFormula_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        
        object result = sheet.GetCellContents("A1");
        Assert.IsInstanceOfType(result, typeof(Formula.Formula));
        Assert.AreEqual(new Formula.Formula("1+1"), result);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_GetEmptyCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();

        string result = (string) sheet.GetCellContents("A1");
        Assert.AreEqual(string.Empty, result);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.GetCellContents("1BADNAME"));
    }
    
    // SetContentsOfCell (string) tests
    [TestMethod]
    public void SpreadsheetSetCellContentsString_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetContentsOfCell("1BADNAME", "placeholder"));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_MixedCaseLongName_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("aEiOu123", "placeholder");
        string result = (string) sheet.GetCellContents("aEiOu123");
        Assert.AreEqual("placeholder", result);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsIListOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        sheet.SetContentsOfCell("C3", "=A1+4");
        object result = sheet.SetContentsOfCell("A1", "placeholder");
        Assert.IsInstanceOfType(result, typeof(IList<string>));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsValidDependentsOrderOneDependent_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        IList<string> result = sheet.SetContentsOfCell("A1", "placeholder");
        Assert.HasCount(2, result);
        Assert.AreEqual("A1", result[0]);
        Assert.AreEqual("B2", result[1]);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsValidDependentsOrderDependentLine_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyLine(sheet);
        IList<string> result = sheet.SetContentsOfCell("A1", "placeholder");
        List<string> expected = new List<string>(new List<string>(["A1", "B2", "A3", "B3", "D1", "E2"]));
        Assert.HasCount(6, result);
        for (int i = 0; i < 6; i++)
        {
            Assert.AreEqual(expected[i], result[i]);
        }
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsValidDependentsOrderDependentTree_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyTree(sheet);

        List<string> result = (List<string>) sheet.SetContentsOfCell("ROOT1", "placeholder");
        Assert.HasCount(9, result);
        Assert.AreEqual("ROOT1", result[0]);
        List<string> observedNodes = new List<string>();
        for (int i = 0; i < 9; i++)
        {
            switch (result[i])
            {
                case "L1":
                    Assert.DoesNotContain("LR1", observedNodes);
                    Assert.DoesNotContain("LL1", observedNodes);
                    break;
                case "R1":
                    Assert.DoesNotContain("RR1", observedNodes);
                    Assert.DoesNotContain("RL1", observedNodes);
                    break;
                case "RL1":
                    Assert.DoesNotContain("RLR1", observedNodes);
                    break;
                case "LL1":
                    Assert.DoesNotContain("LLL1", observedNodes);
                    break;
            }
            observedNodes.Add(result[i]);
        }
    }
    
    // SetContentsOfCell (Formula) tests
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetContentsOfCell("1BADNAME", "=1+1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_MixedCaseLongName_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("aEiOu123", "=1+1");
        Formula.Formula result = (Formula.Formula) sheet.GetCellContents("aEiOu123");
        Assert.AreEqual(new Formula.Formula("1+1"), result);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_ReturnsIListOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        sheet.SetContentsOfCell("C3", "=A1+4");
        object result = sheet.SetContentsOfCell("A1", "=4+4");
        Assert.IsInstanceOfType(result, typeof(IList<string>));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContents_ThrowsCircularException_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B2");
        Assert.Throws<CircularException>(() => sheet.SetContentsOfCell("B2", "=A1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContents_ThrowsDeepCircularException_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyTree(sheet);
        sheet.SetContentsOfCell("ROOT1", "=BAD1");

        Assert.Throws<CircularException>(()=>sheet.SetContentsOfCell("BAD1", "=RLR1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContents_CircularExceptionLeavesSheetUnchanged_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B2");
        try
        {
            sheet.SetContentsOfCell("B2", "=A1");
        }
        catch (CircularException)
        {
            
        }

        object result = sheet.GetCellContents("B2");
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual(string.Empty, (string) result);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_ReturnsValidDependentsOrderOneDependent_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        IList<string> result = sheet.SetContentsOfCell("A1", "=4+4");
        Assert.HasCount(2, result);
        Assert.AreEqual("A1", result[0]);
        Assert.AreEqual("B2", result[1]);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_ReturnsValidDependentsOrderDependentLine_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyLine(sheet);
        IList<string> result = sheet.SetContentsOfCell("A1", "=4+4");
        List<string> expected = new List<string>(new List<string>(["A1", "B2", "A3", "B3", "D1", "E2"]));
        Assert.HasCount(6, result);
        for (int i = 0; i < 6; i++)
        {
            Assert.AreEqual(expected[i], result[i]);
        }
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_ReturnsValidDependentsOrderDependentTree_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyTree(sheet);
        List<string> result = (List<string>) sheet.SetContentsOfCell("ROOT1", "=4+4");
        Assert.HasCount(9, result);
        Assert.AreEqual("ROOT1", result[0]);
        List<string> observedNodes = new List<string>();
        for (int i = 0; i < 9; i++)
        {
            switch (result[i])
            {
                case "L1":
                    Assert.DoesNotContain("LR1", observedNodes);
                    Assert.DoesNotContain("LL1", observedNodes);
                    break;
                case "R1":
                    Assert.DoesNotContain("RR1", observedNodes);
                    Assert.DoesNotContain("RL1", observedNodes);
                    break;
                case "RL1":
                    Assert.DoesNotContain("RLR1", observedNodes);
                    break;
                case "LL1":
                    Assert.DoesNotContain("LLL1", observedNodes);
                    break;
            }
            observedNodes.Add(result[i]);
        }
    }
    
    // SetContentsOfCell (double) tests
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetContentsOfCell("1BADNAME", "1.1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_MixedCaseLongName_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("aEiOu123", "1.1");
        double result = (double) sheet.GetCellContents("aEiOu123");
        Assert.AreEqual(1.1, result, 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsIListOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        sheet.SetContentsOfCell("C3", "=A1+4");
        object result = sheet.SetContentsOfCell("A1", "1.1");
        Assert.IsInstanceOfType(result, typeof(IList<string>));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsValidDependentsOrderOneDependent_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        IList<string> result = sheet.SetContentsOfCell("A1", "1.1");
        Assert.HasCount(2, result);
        Assert.AreEqual("A1", result[0]);
        Assert.AreEqual("B2", result[1]);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsValidDependentsOrderDependentLine_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyLine(sheet);
        List<string> result = (List<string>) sheet.SetContentsOfCell("A1", "1.1");
        List<string> expected = new List<string>(new List<string>(["A1", "B2", "A3", "B3", "D1", "E2"]));
        Assert.HasCount(6, result);
        for (int i = 0; i < 6; i++)
        {
            Assert.AreEqual(expected[i], result[i]);
        }
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsValidDependentsOrderDependentTree_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyTree(sheet);
        List<string> result = (List<string>) sheet.SetContentsOfCell("ROOT1", "1.1");
        Assert.HasCount(9, result);
        Assert.AreEqual("ROOT1", result[0]);
        List<string> observedNodes = new List<string>();
        for (int i = 0; i < 9; i++)
        {
            switch (result[i])
            {
                case "L1":
                    Assert.DoesNotContain("LR1", observedNodes);
                    Assert.DoesNotContain("LL1", observedNodes);
                    break;
                case "R1":
                    Assert.DoesNotContain("RR1", observedNodes);
                    Assert.DoesNotContain("RL1", observedNodes);
                    break;
                case "RL1":
                    Assert.DoesNotContain("RLR1", observedNodes);
                    break;
                case "LL1":
                    Assert.DoesNotContain("LLL1", observedNodes);
                    break;
            }
            observedNodes.Add(result[i]);
        }
    }
    
    // SetContentsOfCell general tests
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_NumberLikeStringsSaveStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "1.1.1");
        sheet.SetContentsOfCell("B1", "1ee1");
        sheet.SetContentsOfCell("C1", "1ee-1");
        sheet.SetContentsOfCell("D1", "four");
        Assert.AreEqual("1.1.1", (string) sheet.GetCellContents("A1"));
        Assert.AreEqual("1ee1", (string) sheet.GetCellContents("B1"));
        Assert.AreEqual("1ee-1", (string) sheet.GetCellContents("C1"));
        Assert.AreEqual("four", (string) sheet.GetCellContents("D1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_FormulaLikeStringsSaveStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "!=1+1");
        sheet.SetContentsOfCell("B1", "'=1+1");
        sheet.SetContentsOfCell("C1", " =1+1");
        sheet.SetContentsOfCell("D1", ">1+1");
        sheet.SetContentsOfCell("E1", "1+1");
        Assert.AreEqual("!=1+1", (string) sheet.GetCellContents("A1"));
        Assert.AreEqual("'=1+1", (string) sheet.GetCellContents("B1"));
        Assert.AreEqual(" =1+1", (string) sheet.GetCellContents("C1"));
        Assert.AreEqual(">1+1", (string) sheet.GetCellContents("D1"));
        Assert.AreEqual("1+1", (string) sheet.GetCellContents("E1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_SciNoteDoubles_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "1e9");
        sheet.SetContentsOfCell("B1", "1E9");
        sheet.SetContentsOfCell("C1", "1e-9");
        Assert.AreEqual(1000000000, (double) sheet.GetCellContents("A1"));
        Assert.AreEqual(1000000000, (double) sheet.GetCellContents("B1"));
        Assert.AreEqual(.000000001, (double) sheet.GetCellContents("C1"), 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_Integers_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "1");
        sheet.SetContentsOfCell("B1", "0");
        sheet.SetContentsOfCell("C1", "100");
        Assert.AreEqual(1, (double) sheet.GetCellContents("A1"));
        Assert.AreEqual(0, (double) sheet.GetCellContents("B1"));
        Assert.AreEqual(100, (double) sheet.GetCellContents("C1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_BadFormulaThrowsException_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<Formula.FormulaFormatException>(() => sheet.SetContentsOfCell("A1", "=1/0"));
        Assert.Throws<Formula.FormulaFormatException>(() => sheet.SetContentsOfCell("A1", "=10pcChicken"));
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_BadFormulaMakesNoChange_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        try
        {
            sheet.SetContentsOfCell("A1", "=10pcChicken");
        }
        catch{}

        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(0, result);
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_NonsenseStringsSaveAsStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "alf14jAEFs");
        sheet.SetContentsOfCell("B1", "A formula dog jumped over the cow");
        sheet.SetContentsOfCell("C1", "12034981b0dn 10914n01932 4810n2n04981n");
        Assert.AreEqual("alf14jAEFs", (string) sheet.GetCellContents("A1"));
        Assert.AreEqual("A formula dog jumped over the cow", (string) sheet.GetCellContents("B1"));
        Assert.AreEqual("12034981b0dn 10914n01932 4810n2n04981n", (string) sheet.GetCellContents("C1"));
    }
    
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_ReplaceDependenciesWithNone_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B1+C1");
        sheet.SetContentsOfCell("B1", "=1+1");
        sheet.SetContentsOfCell("C1", "=5+1");
        sheet.SetContentsOfCell("A1", "=9+1");
        IList<string> result = sheet.SetContentsOfCell("B1", "=9+1");
        Assert.HasCount(1, result);
        Assert.Contains("B1", result);
    }
    
    // GetCellValue tests
    [TestMethod]
    public void SpreadsheetGetCellValue_InvalidDependee_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B1+C1");
        sheet.SetContentsOfCell("B1", "=1+1");
        sheet.SetContentsOfCell("C1", "=5+1");
        sheet.SetContentsOfCell("B1", "chicken");
        object contents = sheet.GetCellValue("A1");
        Assert.IsInstanceOfType(contents, typeof(Formula.FormulaError));
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_BadName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B1+C1");
        Assert.Throws<InvalidNameException>(()=>sheet.GetCellValue("1A"));
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_EmptyCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        object contents = sheet.GetCellValue("A1");
        Assert.IsInstanceOfType(contents, typeof(string));
        Assert.AreEqual(string.Empty, (string) contents);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_EmptiedCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "chicken");
        sheet.SetContentsOfCell("A1", string.Empty); 
        object contents = sheet.GetCellValue("A1");
        Assert.IsInstanceOfType(contents, typeof(string));
        Assert.AreEqual(string.Empty, (string) contents);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_FullCellString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "chicken");
        object contents = sheet.GetCellValue("A1");
        Assert.IsInstanceOfType(contents, typeof(string));
        Assert.AreEqual("chicken", (string) contents);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_FullCellFormula_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        object contents = sheet.GetCellValue("A1");
        Assert.IsInstanceOfType(contents, typeof(double));
        Assert.AreEqual(2, (double) contents, 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_FullCellDouble_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "1.01");
        object contents = sheet.GetCellValue("A1");
        Assert.IsInstanceOfType(contents, typeof(double));
        Assert.AreEqual(1.01, (double) contents);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_RunsInO1_Valid()
    {
        Stopwatch timer = new Stopwatch();
        Spreadsheet sheet = new Spreadsheet();
        string formula = "=137*134*133*131*98*7*3*1*1*1*34*42*7*300070001*500001425252525252525252525";
        sheet.SetContentsOfCell("A1", formula);
        timer.Start();
        for (int i = 0; i < 1000; i++)
        {
            _ = sheet.GetCellValue("A1");
        }
        timer.Stop();
        Assert.IsLessThan(100, timer.ElapsedMilliseconds);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellValue_LowercaseAccess_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "chicken");
        string result = (string) sheet.GetCellValue("a1");
        Assert.AreEqual("chicken", result);
    }
    
    // [] access operator tests
    [TestMethod]
    public void SpreadsheetBrackets_InvalidDependee_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B1+C1");
        sheet.SetContentsOfCell("B1", "=1+1");
        sheet.SetContentsOfCell("C1", "=5+1");
        sheet.SetContentsOfCell("B1", "chicken");
        object contents = sheet["A1"];
        Assert.IsInstanceOfType(contents, typeof(Formula.FormulaError));
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_BadName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=B1+C1");
        Assert.Throws<InvalidNameException>(()=>sheet["1A"]);
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_EmptyCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        object contents = sheet["A1"];
        Assert.IsInstanceOfType(contents, typeof(string));
        Assert.AreEqual(string.Empty, (string) contents);
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_EmptiedCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "chicken");
        sheet.SetContentsOfCell("A1", string.Empty);
        object contents = sheet["A1"];
        Assert.IsInstanceOfType(contents, typeof(string));
        Assert.AreEqual(string.Empty, (string) contents);
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_FullCellString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "chicken");
        sheet.SetContentsOfCell("A1", string.Empty);
        object contents = sheet["A1"];
        Assert.IsInstanceOfType(contents, typeof(string));
        Assert.AreEqual(string.Empty, (string) contents);
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_FullCellFormula_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        object contents = sheet["A1"];
        Assert.IsInstanceOfType(contents, typeof(double));
        Assert.AreEqual(2, (double) contents, 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_FullCellDouble_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "1.01");
        object contents = sheet["A1"];
        Assert.IsInstanceOfType(contents, typeof(double));
        Assert.AreEqual(1.01, (double) contents);
    }
    
    [TestMethod]
    public void SpreadsheetBrackets_RunsInO1_Valid()
    {
        Stopwatch timer = new Stopwatch();
        Spreadsheet sheet = new Spreadsheet();
        string formula = "=137*134*133*131*98*7*3*1*1*1*34*42*7*300070001*500001425252525252525252525";
        sheet.SetContentsOfCell("A1", formula);
        timer.Start();
        for (int i = 0; i < 1000; i++)
        {
            _ = sheet["A1"];
        }
        timer.Stop();
        Assert.IsLessThan(100, timer.ElapsedMilliseconds);
    }

    [TestMethod]
    public void SpreadsheetBrackets_LowercaseAccess_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "chicken");
        string result = (string) sheet["a1"];
        Assert.AreEqual("chicken", result);
    }
    
    
    // Changed Property tests
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterSaving_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        try
        {
            sheet.Save("Testing11.json");
        }
        finally
        {
            File.Delete("Testing11.json");
        }
        
        Assert.IsFalse(sheet.Changed);
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterNewSheet_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.IsFalse(sheet.Changed);
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_TrueAfter1Edit_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        Assert.IsTrue(sheet.Changed);
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_TrueAfterManyEdits_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.SetContentsOfCell("B1", "=1+1");
        sheet.SetContentsOfCell("C1", "1.01");
        sheet.SetContentsOfCell("D1", "=B1");
        Assert.IsTrue(sheet.Changed);
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_TrueAfterReversedEdits_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.SetContentsOfCell("A1", string.Empty);
        Assert.IsTrue(sheet.Changed);
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterOnlyCircularDependency_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        try
        {
            sheet.SetContentsOfCell("A1", "=A1");
        }
        catch{}
        Assert.IsFalse(sheet.Changed);
    }
    
    
    [TestMethod]
    public void SpreadsheetSave_SaveToInvalidDir_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        try
        {
            Assert.Throws<SpreadsheetReadWriteException>(() => sheet.Save("/chicken/nuggets/10pc/Testing3.json"));
        }
        finally
        {
            try
            {
                File.Delete("/chicken/nuggets/10pc/Testing3.json");
            }
            catch{}
        }
        
    }
    
    // More CircularException tests
    [TestMethod]
    public void SpreadsheetCircularException_DependencyReplacesAnother_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet = SetUpDependencyLine(sheet);
        Assert.Throws<CircularException>(()=>sheet.SetContentsOfCell("B2", "=E2"));
    }
    
    // Efficiency tests
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetSave_StressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheet();

        try
        {
            for (int i = 0; i < 1000; i++)
            {
                sheet.Save("placeholder12.json");
            }
        }
        finally
        {
            File.Delete("placeholder12.json");

        }
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetSave_DependencyStressTest_Valid()
    {
        Stopwatch timer = new Stopwatch();
        Spreadsheet sheet = CreateLargeSpreadsheetWithDependencies();
        timer.Start();
        try
        {
            for (int i = 0; i < 1000; i++)
            {
                sheet.Save("placeholder13.json");
            }
        }
        finally
        {
            File.Delete("placeholder13.json");
        }
        timer.Stop();
        Debug.WriteLine($"Elapsed Milliseconds: {timer.ElapsedMilliseconds}");
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetFileConstructor_StressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheet();
        try
        {
            sheet.Save("placeholder14.json");
            for (int i = 0; i < 1000; i++)
            {
                _ = new Spreadsheet("placeholder14.json");
            }
        }
        finally
        {
            File.Delete("placeholder14.json");
        }
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetFileConstructor_DependencyStressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheetWithDependencies();
        try
        {
            sheet.Save("placeholder15.json");

            for (int i = 0; i < 1000; i++)
            {
                _ = new Spreadsheet("placeholder15.json");
            }
        }
        finally
        {
            File.Delete("placeholder15.json");
        }
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetGetCellValueBracket_StressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheet();
        List<string> callNames = new List<string>(sheet.GetNamesOfAllNonemptyCells());
        
        
        for (int i = 0; i < 1000; i++)
        {
            _ = sheet.GetCellContents(callNames[i%callNames.Count]);
            _ = sheet[callNames[i%callNames.Count]];
        }
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetGetCellValueBracket_DependencyStressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheetWithDependencies();
        List<string> callNames = new List<string>(sheet.GetNamesOfAllNonemptyCells());
        
        
        for (int i = 0; i < 1000; i++)
        {
            _ = sheet.GetCellContents(callNames[i%callNames.Count]);
            _ = sheet[callNames[i%callNames.Count]];
        }
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_StressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheet();
        List<string> callNames = new List<string>(sheet.GetNamesOfAllNonemptyCells());
        
        for (int i = 0; i < 1000; i++)
        {
            sheet.SetContentsOfCell(callNames[i % callNames.Count], i + ".1");
            sheet.SetContentsOfCell(callNames[i % callNames.Count], "=1+1");
            sheet.SetContentsOfCell(callNames[i % callNames.Count], "chicken");
        }
    }
    
    [Timeout(1000)]
    [TestMethod]
    public void SpreadsheetSetContentsOfCell_DependencyStressTest_Valid()
    {
        Spreadsheet sheet = CreateLargeSpreadsheetWithDependencies();
        List<string> callNames = new List<string>(sheet.GetNamesOfAllNonemptyCells());
        
        for (int i = 0; i < 1000; i++)
        {
            sheet.SetContentsOfCell(callNames[i % callNames.Count], i + ".1");
            sheet.SetContentsOfCell(callNames[i % callNames.Count], "=1+1");
            sheet.SetContentsOfCell(callNames[i % callNames.Count], "chicken");
        }
    }

    [TestMethod]
    [Timeout(1000)]
    public void Spreadsheet_StressTest1_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        string letters = "ABCDEfghi";
        
        for (int i = 0; i < 1000; i++)
        {
            sheet.SetContentsOfCell(letters[i % 9] + i.ToString(), letters[(i + 1) % 9].ToString());
            sheet.SetContentsOfCell(letters[(i+1) % 9] + i.ToString(), "1+"+i);
            sheet.SetContentsOfCell(letters[(i+2) % 9] + i.ToString(), (i / (i + 1)).ToString());
        }

        foreach (string address in sheet.GetNamesOfAllNonemptyCells())
        {
            _ = sheet.GetCellContents(address);
        }
    }
    
    // Spreadsheet File Constructor Tests
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadsSmallFileConstructor_Valid()
    {
        Spreadsheet sheet;
        try
        {
            MakeFileSpreadsheetFile("TestSheetFile21.json");
            sheet = new Spreadsheet("TestSheetFile21.json");
        }
        finally
        {
            File.Delete("TestSheetFile21.json");
        }
        

        Assert.AreEqual(5.0, sheet.GetCellContents("A1"));
        Assert.AreEqual(new Formula.Formula("A1+2"), sheet.GetCellContents("B3"));
        Assert.AreEqual("hello", sheet.GetCellContents("C3"));
        Assert.HasCount(3, sheet.GetNamesOfAllNonemptyCells()); 
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadsLargeFileConstructor_Valid()
    {
        Spreadsheet sheet;
        try
        {
            MakeFileLargeSpreadsheetFile("TestSheetFile22.json");
            sheet = new Spreadsheet("TestSheetFile22.json");        }
        finally
        {
            File.Delete("TestSheetFile22.json");
        }
        Assert.AreEqual(5.0, sheet.GetCellContents("A1"));
        Assert.AreEqual(new Formula.Formula("A1+2"), sheet.GetCellContents("B3"));
        Assert.AreEqual("hello", sheet.GetCellContents("C3"));
        Assert.AreEqual("cow", sheet.GetCellContents("D5"));
        Assert.AreEqual(new Formula.Formula("1+1+A1"),sheet.GetCellContents("E50"));
        Assert.AreEqual(new Formula.Formula("E50+1"), sheet.GetCellContents("FF5"));
        Assert.AreEqual(1.6666, sheet.GetCellContents("V700"));
        Assert.AreEqual(2.0, sheet.GetCellContents("N1"));
        Assert.AreEqual(new Formula.Formula("1+1"), sheet.GetCellContents("B1"));
        Assert.HasCount(9, sheet.GetNamesOfAllNonemptyCells());
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_NonExistFileConstructor_Invalid()
    {
        try
        {
            Assert.Throws<SpreadsheetReadWriteException>(()=>new Spreadsheet("Placeholder23.json"));
        }
        finally
        {
            File.Delete("Placeholder23.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadInvalidFormulaFileConstructor_Invalid()
    {
        try
        {
            MakeFileInvalidFormulaFile("TestSheetFile24.json");
            Assert.Throws<SpreadsheetReadWriteException>(() => new Spreadsheet("TestSheetFile24.json"));
        }
        finally
        {
            File.Delete("TestSheetFile24.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadCircularDependConstructor_Invalid()
    {
        try
        {
            MakeFileInvalidCircularFile("TestSheetFile25.json");
            Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile25.json"));
        }
        finally
        {
            File.Delete("TestSheetFile25.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_UnrelatedFileConstructor_Invalid()
    {
        try
        {
            MakeFileTextSpreadsheetFile("TestSheetFile26.json");
            Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile26.json"));
        }
        finally
        {
            File.Delete("TestSheetFile26.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingDoubleFileConstructor_Invalid()
    {
        try
        {
            MakeFileBadFormattingDoubleNameFile("TestSheetFile27.json");
            Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile27.json"));
        }
        finally
        {
            File.Delete("TestSheetFile27.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingGeneralFileConstructor_Invalid()
    {
        try
        {
            MakeFileBadFormattingFormatNameFile("TestSheetFile28.json");
            Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile28.json"));
        }
        finally
        {
            File.Delete("TestSheetFile28.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_StillOpenFileFileConstructor_Invalid()
    {
        try
        {
            MakeFileSpreadsheetFile("TestSheetFile29.json");
            using (_ = File.Open("TestSheetFile29.json", FileMode.Open))
            {
                Assert.Throws<SpreadsheetReadWriteException>(() =>
                    new Spreadsheet("TestSheetFile29.json"));
            }        }
        finally
        {
            File.Delete("TestSheetFile29.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadCellNameFileConstructor_Invalid()
    {
        try
        {
            MakeFileBadCellNameFile("TestSheetFile30.json");
            Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile30.json"));
        }
        finally
        {
            File.Delete("TestSheetFile30.json");
        }
    }
    
    // Changed property test
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterLoading_Valid()
    {
        try
        {
            MakeFileSpreadsheetFile("TestSheetFile31.json");
            Spreadsheet sheet = new Spreadsheet("TestSheetFile31.json");
            Assert.IsFalse(sheet.Changed);        }
        finally
        {
            File.Delete("TestSheetFile31.json");
        }

    }
    
    // SpreadsheetReadWriteException
    /// <summary>
    ///   Tests to ensure the following have unique error messages in their SpreadsheetReadWriteException's:
    /// <list type="bullet">
    ///   Save: Non-existent file path
    ///   Save: Bad file extension
    ///   Constructor: Loading a non-existent file
    ///   Constructor: Loading a file that is badly formatted
    ///   Constructor: Loading a file with an invalid formula
    ///   Constructor: Loading a file with a circular dependency
    ///   Constructor: Loading a file with an invalid cell name
    /// </list>
    /// </summary>
    [TestMethod]
    public void SpreadsheetReadWriteException_DescriptiveUniqueMessages_Valid()
    {
        HashSet<string> messages = new HashSet<string>();
        Spreadsheet sheet = new Spreadsheet();

        try
        {
            sheet.Save("/chicken/nuggets/something32.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        finally
        {
            try
            {
                File.Delete("/chicken/nuggets/something32.json");
            }
            catch{}
        }
        
        try
        {
            sheet.Save("chicken33.xlsx");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        finally
        {
            File.Delete("chicken33.xlsx");
        }
        
        try
        {
            _ = new Spreadsheet("aelfkjawefchicken34.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        
        try
        {
            MakeFileBadFormattingFormatNameFile("TestSheetFile35.json");
            _ = new Spreadsheet("TestSheetFile35.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        finally
        {
            File.Delete("TestSheetFile35.json");
        }
        
        try
        {
            MakeFileInvalidFormulaFile("TestSheetFile36.json");
            _ = new Spreadsheet("TestSheetFile36.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        {
            File.Delete("TestSheetFile36.json");
        }
        
        try
        {
            MakeFileInvalidCircularFile("TestSheetFile37.json");
            _ = new Spreadsheet("TestSheetFile37.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        {
            File.Delete("TestSheetFile37.json");
        }
        
        try
        {
            MakeFileBadCellNameFile("TestSheetFile38.json");
            _ = new Spreadsheet("TestSheetFile38.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        {
            File.Delete("TestSheetFile38.json");
        }
        
        Assert.HasCount(7, messages);
        }
    
    // Save tests
    [TestMethod]
    public void SpreadsheetSave_ReloadsSavedFile_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.SetContentsOfCell("B1", "pig");

        try
        {
            sheet.Save("TestSheetFile39.json");
            Spreadsheet newSheet = new Spreadsheet("TestSheetFile39.json");
            Assert.AreEqual(sheet.GetNamesOfAllNonemptyCells().Count, newSheet.GetNamesOfAllNonemptyCells().Count);
            Assert.AreEqual(sheet["A1"], newSheet["A1"]);
            Assert.AreEqual(sheet["B1"], newSheet["B1"]);
        }
        finally
        {
            File.Delete("TestSheetFile39.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesInJson_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        
        try
        {
            sheet.Save("TestSheetFile40.json");

            using (FileStream file = File.Open("TestSheetFile40.json", FileMode.Open))
            {
                using (_ = JsonDocument.Parse(file))
                {
                
                }
            }
        }
        finally
        {
            File.Delete("TestSheetFile40.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveOtherFileType_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        try
        {
            Assert.Throws<SpreadsheetReadWriteException>(() => sheet.Save("TestSheetFile50.txt"));
        }
        finally
        {
            File.Delete("TestSheetFile50.txt");
        }
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveFileExtension_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        try
        {
            sheet.Save("TestSheetFile51");
        }
        finally
        {
            File.Delete("TestSheetFile51");
        }
    }
    
    [TestMethod]
    public void SpreadsheetSave_OverwritesExistingFile_Valid()
    {
        try
        {
            Spreadsheet sheet = new Spreadsheet();
            sheet.SetContentsOfCell("A1", "cow");
            sheet.Save("TestSheetFile52.json");

            Spreadsheet newSheet = new Spreadsheet();
            newSheet.SetContentsOfCell("A1", "chicken");
            newSheet.Save("TestSheetFile52.json");

            Spreadsheet sheet3 = new Spreadsheet("TestSheetFile52.json");
            Assert.HasCount(1, sheet3.GetNamesOfAllNonemptyCells());
            Assert.AreEqual("chicken", (string)sheet3.GetCellContents("A1"));
        }
        finally
        {
            File.Delete("TestSheetFile52.json");
        }
    }
    
    [TestMethod]
    public void SpreadsheetSave_UsesCorrectJSONSchemaFull_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.SetContentsOfCell("B1", "=1+1");
        sheet.SetContentsOfCell("C1", "1.1");
        try
        {
            sheet.Save("TestSheetFile53.json");

            using (FileStream file = File.Open("TestSheetFile53.json", FileMode.Open))
            {
                using StreamReader reader = new StreamReader(file);
                string stringFile = reader.ReadToEnd();

                Assert.Contains("Cells", stringFile);
                Assert.Contains("{", stringFile);
                Assert.Contains("}", stringFile);
                Assert.Contains(":", stringFile);
                Assert.Contains("StringForm", stringFile);

                Spreadsheet newSheet = JsonSerializer.Deserialize<Spreadsheet>(stringFile);
                ISet<string> cells = newSheet.GetNamesOfAllNonemptyCells();
                Assert.HasCount(3, cells);
            }
        }
        finally
        {
            File.Delete("TestSheetFile53.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetSave_UsesCorrectJSONSchemaEmpty_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        try
        {
            sheet.Save("TestSheetFile54.json");

            using (FileStream file = File.Open("TestSheetFile54.json", FileMode.Open))
            {
                using StreamReader reader = new StreamReader(file);
                string stringFile = reader.ReadToEnd();
                Assert.Contains("Cells", stringFile);
                Assert.Contains("{", stringFile);
                Assert.Contains("}", stringFile);
                Assert.Contains(":", stringFile);
                Assert.DoesNotContain("StringForm", stringFile);

                Spreadsheet newSheet = JsonSerializer.Deserialize<Spreadsheet>(stringFile);
                ISet<string> cells = newSheet.GetNamesOfAllNonemptyCells();
                Assert.HasCount(0, cells);
            }
        }
        finally
        {
            File.Delete("TestSheetFile54.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesEmptySpreadsheetCellsAsEmptyObj_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        try
        {
            sheet.Save("TestSheetFile55.json");

            using (FileStream file = File.Open("TestSheetFile55.json", FileMode.Open))
            {
                using StreamReader reader = new StreamReader(file);
                string stringFile = reader.ReadToEnd();
                Assert.MatchesRegex(@"{\s*""Cells""\s*:\s*{\s*}\s*}", stringFile);
            }
        }
        finally
        {
            File.Delete("TestSheetFile55.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesDoublesUsingToString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        double d = 1.1000;
        double d2 = 10;
        double d3 = -4.5;
        sheet.SetContentsOfCell("A1", "1.1000");
        sheet.SetContentsOfCell("B1", "10");
        sheet.SetContentsOfCell("C1", "-4.5");
        try
        {
            sheet.Save("TestSheetFile56.json");

            using (FileStream file = File.Open("TestSheetFile56.json", FileMode.Open))
            {
                using StreamReader reader = new StreamReader(file);
                string stringFile = reader.ReadToEnd();

                Assert.Contains("\"" + d + "\"", stringFile);
                Assert.Contains("\"" + d2 + "\"", stringFile);
                Assert.Contains("\"" + d3 + "\"", stringFile);
            }
        }
        finally
        {
            File.Delete("TestSheetFile56.json");
        }

    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesFormulasUsingEquals_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B1", "=A1");
        try
        {
            sheet.Save("TestSheetFile57.json");

            using (FileStream file = File.Open("TestSheetFile57.json", FileMode.Open))
            {
                using StreamReader reader = new StreamReader(file);
                string stringFile = reader.ReadToEnd();
                Assert.MatchesRegex(@"""=1(\+|\\u002B)1""", stringFile);
                Assert.Contains("\"=A1\"", stringFile);
            }
        }
        finally
        {
            File.Delete("TestSheetFile57.json");
        }

    }
    
    // Helper methods
    
    /// <summary>
    ///   Sets up a line of dependencies that is non-circular, such that E2 depends on D1, which depends on B3, etc.
    /// </summary>
    /// <param name="sheet">The <see cref="Spreadsheet"/> to be modified</param>
    /// <returns>The modified <see cref="Spreadsheet"/> with the dependency line</returns>
    private Spreadsheet SetUpDependencyLine(Spreadsheet sheet)
    {
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B2", "=A1+3");
        sheet.SetContentsOfCell("A3", "=B2");
        sheet.SetContentsOfCell("B3", "=A3");
        sheet.SetContentsOfCell("D1", "=B3");
        sheet.SetContentsOfCell("E2", "=D1+1");
        return sheet;
    }

    /// <summary>
    ///   Sets up a tree of dependencies that is non-circular.
    ///   The root of the tree is "ROOT," the first right node is "R1," and the first right node of "R1" is "RR1" etc.
    ///   "R" means right and "L" means left.
    /// </summary>
    /// <param name="sheet">The <see cref="Spreadsheet"/> to be modified</param>
    /// <returns>The modified <see cref="Spreadsheet"/> with the dependency tree</returns>
    private Spreadsheet SetUpDependencyTree(Spreadsheet sheet)
    {
        sheet.SetContentsOfCell("ROOT1", "=1+1");
        sheet.SetContentsOfCell("L1", "=ROOT1");
        sheet.SetContentsOfCell("R1", "=ROOT1");
        sheet.SetContentsOfCell("RR1", "=R1");
        sheet.SetContentsOfCell("RL1", "=R1");
        sheet.SetContentsOfCell("LR1", "=L1");
        sheet.SetContentsOfCell("LL1", "=L1");
        sheet.SetContentsOfCell("RLR1", "=RL1");
        sheet.SetContentsOfCell("LLL1", "=LL1");
        return sheet;
    }

    /// <summary>
    ///   Helper method that builds a large spreadsheet with number, string, and formula strings.
    /// </summary>
    /// <returns>A large Spreadsheet object</returns>
    private Spreadsheet CreateLargeSpreadsheet()
    {
        string letters = "ABCEDFGHijklmnopqrstuvWXYZ";
        Spreadsheet sheet = new Spreadsheet();
        for (int i = 0; i < 1000; i++)
        {
            sheet.SetContentsOfCell(letters[i % 26] + i.ToString(), i.ToString());
            sheet.SetContentsOfCell(letters[(i+1) % 26] + i.ToString(), "="+i+"+"+i);
            sheet.SetContentsOfCell(letters[(i+2) % 26] + i.ToString(), letters[i%26].ToString());
        }

        return sheet;
    }
    
    /// <summary>
    ///   Helper method that builds a large spreadsheet with number, string, and formula strings.
    ///   Creates a long string of dependencies within.
    /// </summary>
    /// <returns>A large Spreadsheet object</returns>
    private Spreadsheet CreateLargeSpreadsheetWithDependencies()
    {
        string letters = "ABCEDFGHijklmnopqrstuvWXYZ";
        Spreadsheet sheet = new Spreadsheet();
        for (int i = 0; i < 1000; i++)
        {
            sheet.SetContentsOfCell(letters[i % 26] + i.ToString(), i.ToString());
            sheet.SetContentsOfCell(letters[(i+1) % 26] + "1" + i.ToString(),
                "="+letters[i%26] + "1" + i + "+" + letters[i%26] + i + "+" + letters[i%26] + i + "2");
            sheet.SetContentsOfCell(letters[(i+2) % 26] + "2" + i.ToString(), letters[i%26].ToString());
        }

        return sheet;
    }
    
        /// <summary>
    ///   Variable stores a json file in string format with an invalid cell name. For use in dynamic file creation for
    ///   testing.
    /// </summary>
    private string _badCellNameFile = "{\n  \"Cells\": {\n    \"Chicken\": {\n      \"StringForm\": \"5\"\n    },\n" +
                                      "    \"B3\": {\n      \"StringForm\": \"=A1+2\"\n    },\n    \"C3\": {\n" +
                                      "      \"StringForm\": \"hello\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a json file in string format with bad double value formatting.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _badFormattingDoubleFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": 5\n    },\n" +
                                              "    \"B3\": {\n      \"StringForm\": \"=A1+2\"\n    },\n    \"C3\": {" +
                                              "\n      \"StringForm\": \"hello\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a json file in string format with bad overall formatting.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _badFormattingFormatFile = "{\n  \"Cells\": [\n    {\n      \"A1\": {\n        \"StringForm\": " +
                                              "\"5\"\n      }\n    },\n    {\n      \"B3\": {\n        \"Strin" +
                                              "gForm\": \"Formula(A1+2)\"\n      }\n    },\n    {\n      \"C3\": {\n" +
                                              "        \"StringForm\": \"hello\"\n      }\n    }\n  ]\n}";

    /// <summary>
    ///   Variable stores a json file in string format with a circular dependency.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _invalidCircularFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": \"=B3\"\n    },\n" +
                                          "    \"B3\": {\n      \"StringForm\": \"=A1\"\n    },\n    \"C3\": {\n" +
                                          "      \"StringForm\": \"hello\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a json file in string format with an invalid Formula.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _invalidFormulaFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": \"5\"\n    },\n" +
                                         "    \"B3\": {\n      \"StringForm\": \"=1A+2\"\n    },\n    \"C3\": {\n" +
                                         "      \"StringForm\": \"hello\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a small json file in string format.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _spreadsheetFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": \"5\"\n    },\n" +
                                      "    \"B3\": {\n      \"StringForm\": \"=A1+2\"\n    },\n    \"C3\": {\n" +
                                      "      \"StringForm\": \"hello\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a large json file in string format.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _largeSpreadsheetFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": \"5\"\n    },\n" +
                                           "    \"B3\": {\n      \"StringForm\": \"=A1+2\"\n    },\n    \"C3\": {\n" +
                                           "      \"StringForm\": \"hello\"\n    }, \n    \"D5\":\n    {\n" +
                                           "      \"StringForm\": \"cow\" \n    },\n    \"E50\":\n    {\n" +
                                           "      \"StringForm\": \"=1+1+A1\"\n    },\n    \"FF5\":\n    {\n" +
                                           "      \"StringForm\": \"=E50+1\"\n    },\n    \"V700\":\n    {\n" +
                                           "      \"StringForm\": \"1.6666\"\n    },\n    \"N1\":\n    {\n" +
                                           "      \"StringForm\": \"2\"\n    },\n    \"B1\":\n    {\n" +
                                           "      \"StringForm\": \"=1+1\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a json file in string format with very bad text formatting.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _textSpreadsheetFile = "C1: \"frog\",\nB2: \"10.1\",\nD3: \"=A7+1\"";
    
    // Helper methods
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with a bad cell name inside.
    /// </summary>
    private void MakeFileBadCellNameFile(string name)
    {
        File.WriteAllText(name,_badCellNameFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with a badly formatted double inside.
    /// </summary>
    private void MakeFileBadFormattingDoubleNameFile(string name)
    {
        File.WriteAllText(name,_badFormattingDoubleFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with bad overall formatting.
    /// </summary>
    private void MakeFileBadFormattingFormatNameFile(string name)
    {
        File.WriteAllText(name,_badFormattingFormatFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with a circular dependency inside.
    /// </summary>
    private void MakeFileInvalidCircularFile(string name)
    {
        File.WriteAllText(name,_invalidCircularFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with an invalid formula inside.
    /// </summary>
    private void MakeFileInvalidFormulaFile(string name)
    {
        File.WriteAllText(name,_invalidFormulaFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" representing a small Spreadsheet.
    /// </summary>
    private void MakeFileSpreadsheetFile(string name)
    {
        File.WriteAllText(name,_spreadsheetFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" representing a large Spreadsheet.
    /// </summary>
    private void MakeFileLargeSpreadsheetFile(string name)
    {
        File.WriteAllText(name,_largeSpreadsheetFile);
    }
    
    /// <summary>
    ///   Creates a txt file masked as a json file named "TestSheetFile.json" with very bad text formatting.
    /// </summary>
    private void MakeFileTextSpreadsheetFile(string name)
    {
        File.WriteAllText(name,_textSpreadsheetFile);
    }
}