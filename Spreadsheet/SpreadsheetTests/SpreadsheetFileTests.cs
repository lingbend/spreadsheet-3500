using System.Text.Json;
using Spreadsheets;

namespace SpreadsheetTests;

[TestClass]
public sealed class SpreadsheetFileTests
{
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
    ///   Variable stores a json file in string format with bad Formula value formatting.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _badFormattingFormulaFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": \"5\"\n    }," +
                                               "\n    \"B3\": {\n      \"StringForm\": \"Formula(a1+2)\"\n    },\n" +
                                               "    \"C3\": {\n      \"StringForm\": \"hello\"\n    }\n  }\n}";

    /// <summary>
    ///   Variable stores a json file in string format with a circular dependency.
    ///   For use in dynamic file creation for testing.
    /// </summary>
    private string _invalidCircularFile = "{\n  \"Cells\": {\n    \"A1\": {\n      \"StringForm\": \"B3\"\n    },\n" +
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
    private void MakeFileBadCellNameFile()
    {
        File.WriteAllText("TestSheetFile.json",_badCellNameFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with a badly formatted double inside.
    /// </summary>
    private void MakeFileBadFormattingDoubleNameFile()
    {
        File.WriteAllText("TestSheetFile.json",_badFormattingDoubleFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with bad overall formatting.
    /// </summary>
    private void MakeFileBadFormattingFormatNameFile()
    {
        File.WriteAllText("TestSheetFile.json",_badFormattingFormatFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with a badly formatted formula value inside.
    /// </summary>
    private void MakeFileBadFormattingFormulaNameFile()
    {
        File.WriteAllText("TestSheetFile.json",_badFormattingFormulaFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with a circular dependency inside.
    /// </summary>
    private void MakeFilInvalidCircularFile()
    {
        File.WriteAllText("TestSheetFile.json",_invalidCircularFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" with an invalid formula inside.
    /// </summary>
    private void MakeFileInvalidFormulaFile()
    {
        File.WriteAllText("TestSheetFile.json",_invalidFormulaFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" representing a small Spreadsheet.
    /// </summary>
    private void MakeFileSpreadsheetFile()
    {
        File.WriteAllText("TestSheetFile.json",_spreadsheetFile);
    }
    
    /// <summary>
    ///   Creates a json file named "TestSheetFile.json" representing a large Spreadsheet.
    /// </summary>
    private void MakeFileLargeSpreadsheetFile()
    {
        File.WriteAllText("TestSheetFile.json",_largeSpreadsheetFile);
    }
    
    /// <summary>
    ///   Creates a txt file masked as a json file named "TestSheetFile.json" with very bad text formatting.
    /// </summary>
    private void MakeFileTextSpreadsheetFile()
    {
        File.WriteAllText("TestSheetFile.json",_textSpreadsheetFile);
    }
    
    // Spreadsheet File Constructor Tests
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadsSmallFileConstructor_Valid()
    {
        MakeFileSpreadsheetFile();
        Spreadsheet sheet = new Spreadsheet("TestSheetFile.json");
        Assert.AreEqual(5, sheet.GetCellContents("A1"));
        Assert.AreEqual(new Formula.Formula("A1+2"), sheet.GetCellContents("B3"));
        Assert.AreEqual("hello", sheet.GetCellContents("C3"));
        Assert.HasCount(3, sheet.GetNamesOfAllNonemptyCells()); 
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadsLargeFileConstructor_Valid()
    {
        MakeFileLargeSpreadsheetFile();
        Spreadsheet sheet = new Spreadsheet("TestSheetFile.json");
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
        MakeFileInvalidFormulaFile();
        _ = new Spreadsheet("TestSheetFile.json");
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_LoadCircularDependConstructor_Invalid()
    {
        MakeFilInvalidCircularFile();
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_UnrelatedFileConstructor_Invalid()
    {
        MakeFileTextSpreadsheetFile();
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingFormulaFileConstructor_Invalid()
    {
        MakeFileBadFormattingFormulaNameFile();
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingDoubleFileConstructor_Invalid()
    {
        MakeFileBadFormattingDoubleNameFile();
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadFormattingGeneralFileConstructor_Invalid()
    {
        MakeFileBadFormattingFormatNameFile();
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile.json"));
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_StillOpenFileFileConstructor_Invalid()
    {
        MakeFileSpreadsheetFile();
        using (_ = File.Open("TestSheetFile.json", FileMode.Open))
        {
            Assert.Throws<SpreadsheetReadWriteException>(() =>
                new Spreadsheet("TestSheetFile.json"));
        }
    }
    
    [TestMethod]
    public void SpreadsheetFileNameConstructor_BadCellNameFileConstructor_Invalid()
    {
        MakeFileBadCellNameFile();
        Assert.Throws<SpreadsheetReadWriteException>(()=> new Spreadsheet("TestSheetFile.json"));
    }
    
    // Changed property test
    [TestMethod]
    public void SpreadsheetChangedProp_FalseAfterLoading_Valid()
    {
        MakeFileSpreadsheetFile();
        Spreadsheet sheet = new Spreadsheet("TestSheetFile.json");
        Assert.IsFalse(sheet.Changed);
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
            sheet.Save("/chicken/nuggets/something.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        
        try
        {
            sheet.Save("chicken.xlsx");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        
        try
        {
            _ = new Spreadsheet("aelfkjawefchicken.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            messages.Add(ex.Message);
        }
        
        try
        {
            MakeFileBadFormattingFormatNameFile();
            _ = new Spreadsheet("TestSheetFile.json");
            File.Delete("TestSheetFile.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            File.Delete("TestSheetFile.json");
            messages.Add(ex.Message);
        }
        
        try
        {
            MakeFileInvalidFormulaFile();
            _ = new Spreadsheet("TestSheetFile.json");
            File.Delete("TestSheetFile.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            File.Delete("TestSheetFile.json");
            messages.Add(ex.Message);
        }
        
        try
        {
            MakeFilInvalidCircularFile();
            _ = new Spreadsheet("TestSheetFile.json");
            File.Delete("TestSheetFile.json");
        }
        catch (SpreadsheetReadWriteException ex)
        {
            File.Delete("TestSheetFile.json");
            messages.Add(ex.Message);
        }
        
        try
        {
            MakeFileBadCellNameFile();
            _ = new Spreadsheet("TestSheetFile.json");
            // Deferring deletion to cleanup
        }
        catch (SpreadsheetReadWriteException ex)
        {
            // Deferring deletion to cleanup
            messages.Add(ex.Message);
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

        sheet.Save("TestSheetFile.json");
        Spreadsheet newSheet = new Spreadsheet("TestSheetFile.json");
        Assert.AreEqual(sheet, newSheet);
    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesInJson_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.Save("TestSheetFile.json");

        using (FileStream file = File.Open("TestSheetFile.json", FileMode.Open))
        {
            using (_ = JsonDocument.Parse(file))
            {
                
            }
        }
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveOtherFileType_Invalid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        Assert.Throws<SpreadsheetReadWriteException>(()=>sheet.Save("TestSheetFile.txt"));
        
        File.Delete("TestSheetFile.txt");
    }
    
    [TestMethod]
    public void SpreadsheetSave_SaveFileExtension_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.Save("TestSheetFile");
    }
    
    [TestMethod]
    public void SpreadsheetSave_OverwritesExistingFile_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.Save("TestSheetFile.json");
        
        Spreadsheet newSheet = new Spreadsheet();
        newSheet.SetContentsOfCell("A1", "chicken");
        newSheet.Save("TestSheetFile.json");

        Spreadsheet sheet3 = new Spreadsheet("TestSheetFile.json");
        Assert.HasCount(1, sheet3.GetNamesOfAllNonemptyCells());
        Assert.AreEqual("chicken", (string) sheet.GetCellContents("A1"));
    }
    
    [TestMethod]
    public void SpreadsheetSave_UsesCorrectJSONSchemaFull_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "cow");
        sheet.SetContentsOfCell("B1", "=1+1");
        sheet.SetContentsOfCell("C1", "1.1");
        sheet.Save("TestSheetFile.json");

        using (FileStream file = File.Open("TestSheetFile.json", FileMode.Open))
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
    
    [TestMethod]
    public void SpreadsheetSave_UsesCorrectJSONSchemaEmpty_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.Save("TestSheetFile.json");

        using (FileStream file = File.Open("TestSheetFile.json", FileMode.Open))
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
    
    [TestMethod]
    public void SpreadsheetSave_SavesEmptySpreadsheetCellsAsEmptyObj_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.Save("TestSheetFile.json");

        using (FileStream file = File.Open("TestSheetFile.json", FileMode.Open))
        {
            Spreadsheet newSheet = JsonSerializer.Deserialize<Spreadsheet>(file);
            ISet<string> cells = newSheet.GetNamesOfAllNonemptyCells();
            Assert.IsTrue(cells.IsSubsetOf(["A1", "B1", "C1"]));
            Assert.HasCount(3, cells);
            Assert.AreEqual("cow", (string) newSheet.GetCellContents("A1"));
            Assert.AreEqual(new Formula.Formula("1+1"), (Formula.Formula) newSheet.GetCellContents("B1"));
            Assert.AreEqual(1.1, (double) newSheet.GetCellContents("C1"));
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
        sheet.Save("TestSheetFile.json");

        using (FileStream file = File.Open("TestSheetFile.json", FileMode.Open))
        {
            using StreamReader reader = new StreamReader(file);
            string stringFile = reader.ReadToEnd();
            
            Assert.Contains("\"" + d+ "\"", stringFile);
            Assert.Contains("\"" + d2 + "\"", stringFile);
            Assert.Contains("\"" + d3 + "\"", stringFile);
        }
    }
    
    [TestMethod]
    public void SpreadsheetSave_SavesFormulasUsingEquals_Valid()
    {
        Spreadsheet sheet = new Spreadsheet();
        sheet.SetContentsOfCell("A1", "=1+1");
        sheet.SetContentsOfCell("B1", "=A1");
        sheet.Save("TestSheetFile.json");

        using (FileStream file = File.Open("TestSheetFile.json", FileMode.Open))
        {
            using StreamReader reader = new StreamReader(file);
            string stringFile = reader.ReadToEnd();
            Assert.Contains("\"=1+1\"", stringFile);
            Assert.Contains("\"=A1\"", stringFile);
        }
    }
    
    /// <summary>
    ///   Deletes "TestSheetFile.json" file after each test is run.
    /// </summary>
    [TestCleanup]
    public void DeleteFiles()
    {
        try
        {
            File.Delete("TestSheetFile.json");
        }
        catch {}
    }
}