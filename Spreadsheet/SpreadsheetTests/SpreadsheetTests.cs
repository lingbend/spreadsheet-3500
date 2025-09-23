using System.Collections.Immutable;
using Spreadsheets;

namespace SpreadsheetTests;

[TestClass]
public sealed class SpreadsheetTests
{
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
    
    [TestMethod]
    public void SpreadsheetClass_Constructor_Valid()
    {
        _ = new Spreadsheet();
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
        sheet.SetCellContents("A1", "placeholder");
        sheet.SetCellContents("B2", 6.89);
        sheet.SetCellContents("C3", new Formula.Formula("1+1"));
        
        sheet.SetCellContents("A1", string.Empty);
        sheet.SetCellContents("B2", string.Empty);
        sheet.SetCellContents("C3", string.Empty);
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledAddressString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("A1", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledAddressDouble_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("B2", 6.89);
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("B2", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledAddressFormula_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("C3", new Formula.Formula("1+1"));
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("C3", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledMultipleAddresses_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", "placeholder");
        sheet.SetCellContents("B2", "placeholder2");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(2, result);
        Assert.Contains("A1", result);
        Assert.Contains("B2", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsFilledDuplicateContents_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", "placeholder");
        sheet.SetCellContents("B2", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(2, result);
        Assert.Contains("A1", result);
        Assert.Contains("B2", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsBoundaryCell_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A0", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("A0", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetNamesOfAllNonemptyCells_ReturnsLowercase_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("a1", "placeholder");
        
        ISet<string> result = sheet.GetNamesOfAllNonemptyCells();
        Assert.HasCount(1, result);
        Assert.Contains("A1", result);
    }
    
    // tests GetCellContents
    [TestMethod]
    public void SpreadsheetGetCellContents_GetString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", "placeholder");
        
        object result = sheet.GetCellContents("A1");
        Assert.IsInstanceOfType(result, typeof(string));
        Assert.AreEqual("placeholder", result);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_GetDouble_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1",  1.99);
        
        object result = sheet.GetCellContents("A1");
        Assert.IsInstanceOfType(result, typeof(double));
        Assert.AreEqual(1.99, (double) result, 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_GetFormula_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        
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
    public void SpreadsheetGetCellContents_GetNumericStringAsString_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", "1.06");
        object result = sheet.GetCellContents("A1");
        
        Assert.IsInstanceOfType(result, typeof(string));
    }
    
    [TestMethod]
    public void SpreadsheetGetCellContents_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.GetCellContents("1BADNAME"));
    }
    
    // SetCellContents (string) tests
    [TestMethod]
    public void SpreadsheetSetCellContentsString_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetCellContents("1BADNAME", "placeholder"));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_MixedCaseLongName_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("aEiOu123", "placeholder");
        string result = (string) sheet.GetCellContents("aEiOu123");
        Assert.AreEqual("placeholder", result);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsIListOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        sheet.SetCellContents("C3", new Formula.Formula("A1+4"));
        object result = sheet.SetCellContents("A1", "placeholder");
        Assert.IsInstanceOfType(result, typeof(IList<string>));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsValidDependentsOrderOneDependent_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        IList<string> result = sheet.SetCellContents("A1", "placeholder");
        Assert.HasCount(2, result);
        Assert.AreEqual("A1", result[0]);
        Assert.AreEqual("B2", result[1]);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsString_ReturnsValidDependentsOrderDependentLine_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        sheet.SetCellContents("A3", new Formula.Formula("B2"));
        sheet.SetCellContents("B3", new Formula.Formula("A3"));
        sheet.SetCellContents("D1", new Formula.Formula("B3"));
        sheet.SetCellContents("E2", new Formula.Formula("D1+1"));
        IList<string> result = sheet.SetCellContents("A1", "placeholder");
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
        sheet.SetCellContents("ROOT1", new Formula.Formula("1+1"));
        sheet.SetCellContents("L1", new Formula.Formula("ROOT1"));
        sheet.SetCellContents("R1", new Formula.Formula("ROOT1"));
        sheet.SetCellContents("RR1", new Formula.Formula("R1"));
        sheet.SetCellContents("RL1", new Formula.Formula("R1"));
        sheet.SetCellContents("LR1", new Formula.Formula("L1"));
        sheet.SetCellContents("LL1", new Formula.Formula("L1"));
        sheet.SetCellContents("RLR1", new Formula.Formula("RL1"));
        sheet.SetCellContents("LLL1", new Formula.Formula("LL1"));
        List<string> result = (List<string>) sheet.SetCellContents("ROOT1", "placeholder");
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
    
    // SetCellContents (Formula) tests
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetCellContents("1BADNAME", new Formula.Formula("1+1")));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_MixedCaseLongName_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("aEiOu123", new Formula.Formula("1+1"));
        Formula.Formula result = (Formula.Formula) sheet.GetCellContents("aEiOu123");
        Assert.AreEqual(new Formula.Formula("1+1"), result);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_ReturnsIListOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        sheet.SetCellContents("C3", new Formula.Formula("A1+4"));
        object result = sheet.SetCellContents("A1", new Formula.Formula("4+4"));
        Assert.IsInstanceOfType(result, typeof(IList<string>));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContents_ThrowsCircularException_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("B2"));
        Assert.Throws<CircularException>(() => sheet.SetCellContents("B2", new Formula.Formula("A1")));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContents_CircularExceptionLeavesSheetUnchanged_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("B2"));
        try
        {
            sheet.SetCellContents("B2", new Formula.Formula("A1"));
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
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        IList<string> result = sheet.SetCellContents("A1", new Formula.Formula("4+4"));
        Assert.HasCount(2, result);
        Assert.AreEqual("A1", result[0]);
        Assert.AreEqual("B2", result[1]);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsFormula_ReturnsValidDependentsOrderDependentLine_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        sheet.SetCellContents("A3", new Formula.Formula("B2"));
        sheet.SetCellContents("B3", new Formula.Formula("A3"));
        sheet.SetCellContents("D1", new Formula.Formula("B3"));
        sheet.SetCellContents("E2", new Formula.Formula("D1+1"));
        IList<string> result = sheet.SetCellContents("A1", new Formula.Formula("4+4"));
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
        sheet.SetCellContents("ROOT1", new Formula.Formula("1+1"));
        sheet.SetCellContents("L1", new Formula.Formula("ROOT1"));
        sheet.SetCellContents("R1", new Formula.Formula("ROOT1"));
        sheet.SetCellContents("RR1", new Formula.Formula("R1"));
        sheet.SetCellContents("RL1", new Formula.Formula("R1"));
        sheet.SetCellContents("LR1", new Formula.Formula("L1"));
        sheet.SetCellContents("LL1", new Formula.Formula("L1"));
        sheet.SetCellContents("RLR1", new Formula.Formula("RL1"));
        sheet.SetCellContents("LLL1", new Formula.Formula("LL1"));
        List<string> result = (List<string>) sheet.SetCellContents("ROOT1", new Formula.Formula("4+4"));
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
    
    // SetCellContents (double) tests
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_BadCellName_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        Assert.Throws<InvalidNameException>(() => sheet.SetCellContents("1BADNAME", 1.1));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_MixedCaseLongName_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("aEiOu123", 1.1);
        double result = (double) sheet.GetCellContents("aEiOu123");
        Assert.AreEqual(1.1, result, 1e-9);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsIListOfStrings_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        sheet.SetCellContents("C3", new Formula.Formula("A1+4"));
        object result = sheet.SetCellContents("A1", 1.1);
        Assert.IsInstanceOfType(result, typeof(IList<string>));
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsValidDependentsOrderOneDependent_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        IList<string> result = sheet.SetCellContents("A1", 1.1);
        Assert.HasCount(2, result);
        Assert.AreEqual("A1", result[0]);
        Assert.AreEqual("B2", result[1]);
    }
    
    [TestMethod]
    public void SpreadsheetSetCellContentsDouble_ReturnsValidDependentsOrderDependentLine_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetCellContents("A1", new Formula.Formula("1+1"));
        sheet.SetCellContents("B2", new Formula.Formula("A1+3"));
        sheet.SetCellContents("A3", new Formula.Formula("B2"));
        sheet.SetCellContents("B3", new Formula.Formula("A3"));
        sheet.SetCellContents("D1", new Formula.Formula("B3"));
        sheet.SetCellContents("E2", new Formula.Formula("D1+1"));
        List<string> result = (List<string>) sheet.SetCellContents("A1", 1.1);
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
        sheet.SetCellContents("ROOT1", new Formula.Formula("1+1"));
        sheet.SetCellContents("L1", new Formula.Formula("ROOT1"));
        sheet.SetCellContents("R1", new Formula.Formula("ROOT1"));
        sheet.SetCellContents("RR1", new Formula.Formula("R1"));
        sheet.SetCellContents("RL1", new Formula.Formula("R1"));
        sheet.SetCellContents("LR1", new Formula.Formula("L1"));
        sheet.SetCellContents("LL1", new Formula.Formula("L1"));
        sheet.SetCellContents("RLR1", new Formula.Formula("RL1"));
        sheet.SetCellContents("LLL1", new Formula.Formula("LL1"));
        List<string> result = (List<string>) sheet.SetCellContents("ROOT1", 1.1);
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
    
    // Efficiency tests
    [TestMethod]
    [Timeout(2000)]
    public void Spreadsheet_StressTest_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        string letters = "ABCDEfghi";
        
        for (int i = 0; i < 1000; i++)
        {
            sheet.SetCellContents(letters[i % 9] + i.ToString(), letters[(i + 1) % 9].ToString());
            sheet.SetCellContents(letters[(i+1) % 9] + i.ToString(), new Formula.Formula("1+"+i));
            sheet.SetCellContents(letters[(i+2) % 9] + i.ToString(), (double) i / (i+1));
        }

        foreach (string address in sheet.GetNamesOfAllNonemptyCells())
        {
            _ = sheet.GetCellContents(address);
        }
    }
}