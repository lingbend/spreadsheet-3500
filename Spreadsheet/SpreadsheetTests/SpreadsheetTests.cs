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
    
    // Spreadsheet File Constructor Tests
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadsSmallFileConstructor_Valid()
    {
        Spreadsheet sheet = new Spreadsheet("TestJsonFiles/TestSpreadsheetFile.json");
        Assert.AreEqual(5, sheet.GetCellContents("A1"));
        Assert.AreEqual(new Formula.Formula("A1+2"), sheet.GetCellContents("B3"));
        Assert.AreEqual("hello", sheet.GetCellContents("C3"));
        Assert.HasCount(3, sheet.GetNamesOfAllNonemptyCells());
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadsLargeFileConstructor_Valid()
    {
        Spreadsheet sheet = new Spreadsheet("TestJsonFiles/TestLargeSpreadsheetFile.json");
        Assert.AreEqual(5, sheet.GetCellContents("A1"));
        Assert.AreEqual(new Formula.Formula("A1+2"), sheet.GetCellContents("B3"));
        Assert.AreEqual("hello", sheet.GetCellContents("C3"));
        Assert.AreEqual("cow", sheet.GetCellContents("D5"));
        Assert.AreEqual(new Formula.Formula("1+1+A1"),sheet.GetCellContents("E50"));
        Assert.AreEqual(new Formula.Formula("E50+1"), sheet.GetCellContents("FF5"));
        Assert.AreEqual(1.6666, sheet.GetCellContents("V700"));
        Assert.AreEqual(2, sheet.GetCellContents("N1"));
        Assert.AreEqual(new Formula.Formula("1+1"), sheet.GetCellContents("B1"));
        Assert.HasCount(9, sheet.GetNamesOfAllNonemptyCells());
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_NonExistFileConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=>new Spreadsheet("Placeholder.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadInvalidFormulaFileConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestJsonFiles/InvalidFormulaSpreadsheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadCircularDependConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestJsonFiles/InvalidCircularSpreadsheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_UnrelatedFileConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestJsonFiles/TextSpreadsheetFile.txt"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingFormulaFileConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestJsonFiles/BadFormattingFormulaSpreadsheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingDoubleFileConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestJsonFiles/BadFormattingDoubleSpreadsheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingGeneralFileConstructor_Invalid()
    {
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestJsonFiles/BadFormattingFormulaSpreadsheetFile.json"));
    }
    
    // [TestMethod]
    // public void SpreadsheetFileNameConstructor_StillOpenFileFileConstructor_Invalid()
    // {
    //     Spreadsheet sheet = new Spreadsheet();
    // }
    
    // [TestMethod]
    // public void SpreadsheetFileNameConstructor_RelativePathConstructor_Valid()
    // {
    //     Spreadsheet sheet = new Spreadsheet();
    // }
    //
    // [TestMethod]
    // public void SpreadsheetFileNameConstructor_ExplicitPathConstructor_Valid()
    // {
    //     Spreadsheet sheet = new Spreadsheet();
    // }
    
    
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
        catch
        {
            
        }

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
    public void SpreadsheetSetContentsOfCell_NullCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetContentsOfCell(null, "!=1+1"));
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
    
    [Timeout(100)]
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
    public void SpreadsheetChangedProp_FalseAfterLoading_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterSaving_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterNewSheet_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_TrueAfter1Edit_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_TrueAfterManyEdits_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_TrueAfterReversedEdits_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterOnlyCircularDependency_Valid()
    {
        
    }
    
    // Save tests
    [TestMethod]
    public void SpreadsheetSave_ReloadsSavedFile_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesInJson_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_OverwritesExistingFile_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_UsesCorrectJSONSchema_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesEmptySpreadsheetCellsAsEmptyObj_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesDoublesUsingToString_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesFormulasUsingEquals_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveToInvalidDir_Invalid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveFileDNE_Invalid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveToRelativePath_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveToExplicitPath_Valid()
    {
        
    }
    
    [TestMethod]
    public void SpreadsheetSave_ThrowsReadWriteExcept_Invalid()
    {
        
    }
    
    // More CircularException tests
    [TestMethod]
    public void SpreadsheetCircularException_DependencyReplacesAnother_Invalid()
    {
        
    }
    
    // SpreadsheetReadWriteException
    [TestMethod]
    public void SpreadsheetReadWriteException_DescriptiveUniqueMessages_Valid()
    {
        // TODO: test messages for save to fake dir, DNE file
        // TODO: test messages for setcell circular, bad formula, DNE file, bad format, bad formula
        
    }
    
    // More stress tests
    
    
    //-	These will take longer than before
    //-	Large #s of cells and long dependency chains

    
    // Efficiency tests
    [TestMethod]
    [Timeout(2000)]
    public void Spreadsheet_StressTest_Valid()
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
}