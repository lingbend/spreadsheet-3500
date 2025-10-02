using System.Diagnostics;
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
            TryDelete("Testing11.json");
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
            TryDelete("/chicken/nuggets/10pc/Testing3.json");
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
            TryDelete("placeholder12.json");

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
            TryDelete("placeholder13.json");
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
            TryDelete("placeholder14.json");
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
            TryDelete("placeholder15.json");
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
    ///   If tests fail, cleans up any undeleted placeholder files.
    /// </summary>
    [ClassCleanup]
    public static void DeletePlaceholderFile()
    {
        try
        {
            File.Delete("placeholder.json");
        }
        catch{}
    }
    
    public static void TryDelete(string fileName)
    {
        try
        {
            File.Delete(fileName);
        }
        catch{}
    }
}