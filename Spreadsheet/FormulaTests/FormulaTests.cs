// <copyright file="FormulaSyntaxTests.cs" company="UofU-CS3500">
//   Copyright 2024 UofU-CS3500. All rights reserved.
// </copyright>
// <authors> Benjamin Lingwall </authors>
// <date> [Fall 2025] </date>

using System.Diagnostics;
using System.Runtime.InteropServices.ComTypes;

namespace FormulaTests;

using Formula; // Change this using statement to use different formula implementations.

/// <summary>
///   <para>
///     The following class shows the basics of how to use the MSTest framework,
///     including:
///   </para>
///   <list type="number">
///     <item> How to catch exceptions. </item>
///     <item> How a test of valid code should look. </item>
///   </list>
/// </summary>
[TestClass]
public class FormulaSyntaxTests
{
    // --- Tests for One Token Rule ---
    [TestMethod]
    public void FormulaConstructor_TestNoTokens_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula(string.Empty));
    }

    [TestMethod]
    public void FormulaConstructor_OneTokenNumber_Valid()
    {
        _ = new Formula("145");
    }

    [TestMethod]
    public void FormulaConstructor_OneTokenLetter_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("a"));
    }

    [TestMethod]
    public void FormulaConstructor_OneTokenOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("*"));
    }

    [TestMethod]
    public void FormulaConstructor_OneTokenParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("("));
    }

    [TestMethod]
    public void FormulaConstructor_OneTokenVariable_Valid()
    {
        _ = new Formula("x1");
    }

    // --- Tests for Valid Tokens Rule ---
    [TestMethod]
    public void FormulaConstructor_ValidTokens_Valid()
    {
        _ = new Formula("(b2+P1*66-2/99)");
    }

    [TestMethod]
    public void FormulaConstructor_InvalidCharacters_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1+!n3+4r+@+(9%t5)-2o><,&[]{}!#%"));
    }

    [TestMethod]
    public void FormulaConstructor_InvalidModuloOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("6%3"));
    }

    [TestMethod]
    public void FormulaConstructor_InvalidBackslashOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("6\\3"));
    }

    [TestMethod]
    public void FormulaConstructor_InvalidBangOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("3+!6"));
    }

    [TestMethod]
    public void FormulaConstructor_ValidPlusOperator_Valid()
    {
        _ = new Formula("6+3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidMinusOperator_Valid()
    {
        _ = new Formula("6-3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidSlashOperator_Valid()
    {
        _ = new Formula("6/3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidTimesOperator_Valid()
    {
        _ = new Formula("6*3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidFloatNumber_Valid()
    {
        _ = new Formula("6.35345+3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidDoubleDigitNumber_Valid()
    {
        _ = new Formula("65+31");
    }

    [TestMethod]
    public void FormulaConstructor_ValidLongNumber_Valid()
    {
        _ = new Formula("12124124+322222222");
    }

    [TestMethod]
    public void FormulaConstructor_ValidCapsScientificNumber_Valid()
    {
        _ = new Formula("6E2+3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidLowerScientificNumber_Valid()
    {
        _ = new Formula("6e2+3");
    }

    [TestMethod]
    public void FormulaConstructor_ValidNegativeExpoScientificNumber_Valid()
    {
        _ = new Formula("8e-3+3");
    }

    [TestMethod]
    public void FormulaConstructor_InvalidELetterScientificNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("6f2+3"));
    }

    [TestMethod]
    public void FormulaConstructor_InvalidESymbolScientificNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("6$2+3"));
    }

    [TestMethod]
    public void FormulaConstructor_ShortLowerVariable_Valid()
    {
        _ = new Formula("2+r2");
    }

    [TestMethod]
    public void FormulaConstructor_ShortCapsVariable_Valid()
    {
        _ = new Formula("2+R2");
    }

    [TestMethod]
    public void FormulaConstructor_LongMixedVariable_Valid()
    {
        _ = new Formula("2+aslAGaKWE59206872");
    }

    [TestMethod]
    public void FormulaConstructor_ShortLowerBackwardsVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("2+2r"));
    }

    [TestMethod]
    public void FormulaConstructor_LongMixedBackwardsVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("2+59206872aslAGaKWE"));
    }

    // --- Tests for Closing Parentheses Rule ---
    [TestMethod]
    public void FormulaConstructor_ClosingParenthesisSimple_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula(")1+4("));
    }

    [TestMethod]
    public void FormulaConstructor_ClosingParenthesisDouble_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(9+1)-)4+2("));
    }

    [TestMethod]
    public void FormulaConstructor_TooManyClosedParenthesisFirst_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(1+2))(*9"));
    }

    // --- Tests for Balanced Parentheses Rule ---
    // Also tests for a number followed by a closing parenthesis (see extra following rule)
    [TestMethod]
    public void FormulaConstructor_BalancedParenthesisWrapping_Valid()
    {
        _ = new Formula("(1+1)");
    }

    [TestMethod]
    public void FormulaConstructor_BalancedParenthesisStarting_Valid()
    {
        _ = new Formula("(1+1)*9+4");
    }

    [TestMethod]
    public void FormulaConstructor_BalancedParenthesisClosing_Valid()
    {
        _ = new Formula("3*(9/4)");
    }

    [TestMethod]
    public void FormulaConstructor_BalancedParenthesisSideBySide_Valid()
    {
        _ = new Formula("(5+9)*(2-3)");
    }

    [TestMethod]
    public void FormulaConstructor_UnbalancedParenthesis_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(((1+1))"));
    }

    // --- Tests for  First Token Rule ---
    // Also tests for last token as a number, no whitespace, a number followed by an operator (extra following rule) and operator followed by number (operator following rule)
    [TestMethod]
    public void FormulaConstructor_FirstTokenNumber_Valid()
    {
        _ = new Formula("1+1");
    }

    // Also tests for a variable followed by an operator in the extra following rule
    [TestMethod]
    public void FormulaConstructor_FirstTokenVariable_Valid()
    {
        _ = new Formula("x1+1");
    }

    // Also tests opening parenthesis followed by a number and closing parenthesis followed by an operator
    [TestMethod]
    public void FormulaConstructor_FirstTokenOpenParen_Valid()
    {
        _ = new Formula("(1)+1");
    }

    [TestMethod]
    public void FormulaConstructor_FirstTokenClosingParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula(")1+1"));
    }

    [TestMethod]
    public void FormulaConstructor_FirstTokenOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("+1+1"));
    }

    // --- Tests for  Last Token Rule ---
    // Also tests for operator followed by a variable under the operator following rule
    [TestMethod]
    public void FormulaConstructor_LastTokenVariable_Valid()
    {
        _ = new Formula("1+x1");
    }

    [TestMethod]
    public void FormulaConstructor_LastTokenCloseParen_Valid()
    {
        _ = new Formula("1+(1)");
    }

    [TestMethod]
    public void FormulaConstructor_LastTokenOpenParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1+1("));
    }

    [TestMethod]
    public void FormulaConstructor_LastTokenOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1+1+"));
    }

    // --- Tests for Operator Following Rule ---
    [TestMethod]
    public void FormulaConstructor_OperatorFollowedByOpenParen_Valid()
    {
        _ = new Formula("1+(1+1)");
    }

    [TestMethod]
    public void FormulaConstructor_OperatorFollowedByCloseParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(1+)1"));
    }

    [TestMethod]
    public void FormulaConstructor_OperatorFollowedByOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1**1"));
    }

    // --- Tests for Parentheses Following Rule ---
    [TestMethod]
    public void FormulaConstructor_OpenParenFollowedByVariable_Valid()
    {
        _ = new Formula("1+(aa2)");
    }

    // Also tests closing parenthesis followed by a closing parenthesis
    [TestMethod]
    public void FormulaConstructor_OpenParenFollowedByOpenParen_Valid()
    {
        _ = new Formula("1+((1+1))");
    }

    [TestMethod]
    public void FormulaConstructor_OpenParenFollowedByCloseParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("()1+1"));
    }

    [TestMethod]
    public void FormulaConstructor_OpenParenFollowedByOperator_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1(+1)"));
    }

    // --- Tests for Extra Following Rule ---
    [TestMethod]
    public void FormulaConstructor_NumberFollowedByOpenParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("2(1+1)"));
    }

    [TestMethod]
    public void FormulaConstructor_NumberFollowedByNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1 1+1"));
    }

    [TestMethod]
    public void FormulaConstructor_NumberFollowedByVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("1x1+1"));
    }

    [TestMethod]
    public void FormulaConstructor_CloseParenFollowedByOpenParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(2)(1+1)"));
    }

    [TestMethod]
    public void FormulaConstructor_CloseParenFollowedByNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(1)1"));
    }

    [TestMethod]
    public void FormulaConstructor_CloseParenFollowedByVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("(1)x1"));
    }

    [TestMethod]
    public void FormulaConstructor_VariableFollowedByClosingParen_Valid()
    {
        _ = new Formula("(1+x1)+1");
    }

    [TestMethod]
    public void FormulaConstructor_VariableFollowedByOpenParen_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("x2(1+1)"));
    }

    [TestMethod]
    public void FormulaConstructor_VariableFollowedByNumber_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("x1 1+1"));
    }

    [TestMethod]
    public void FormulaConstructor_VariableFollowedByVariable_Invalid()
    {
        Assert.Throws<FormulaFormatException>(() => new Formula("x1x1+1"));
    }

    // --- Tests for Whitespace ---
    [TestMethod]
    public void FormulaConstructor_MixedWhitespace_Valid()
    {
        _ = new Formula("1 +1");
    }

    [TestMethod]
    public void FormulaConstructor_AllWhitespace_Valid()
    {
        _ = new Formula(" 1 + 1 ");
    }

    [TestMethod]
    public void FormulaToString_Numbers_Valid()
    {
        Formula testFormula = new Formula("1.0000+2e4+2");
        Assert.AreEqual("1+20000+2", testFormula.ToString());
    }

    [TestMethod]
    public void FormulaToString_Spaces_Valid()
    {
        Formula testFormula = new Formula("1 + 1");
        Assert.AreEqual("1+1", testFormula.ToString());
    }

    [TestMethod]
    public void FormulaToString_MixedCaseString_Valid()
    {
        Formula testFormula = new Formula("xXx1+cc1+CC2");
        Assert.AreEqual("XXX1+CC1+CC2", testFormula.ToString());
    }

    [TestMethod]
    public void FormulaGetVariables_LotsOfDuplicates_Valid()
    {
        Formula testFormula = new Formula("x1+x1+x1+c1+x1");
        HashSet<string> testSet = new HashSet<string>(["X1", "C1"]);
        Assert.IsTrue(testSet.SetEquals(testFormula.GetVariables()));
    }

    [TestMethod]
    public void FormulaGetVariables_NoVariables_Valid()
    {
        Formula testFormula = new Formula("1+1");
        HashSet<string> testSet = new HashSet<string>([]);
        Assert.IsTrue(testSet.SetEquals(testFormula.GetVariables()));
    }

    [TestMethod]
    public void FormulaGetVariables_PreStoredVariables_Valid()
    {
        Formula testFormula = new Formula("x1+1+c1");
        HashSet<string> testSet = new HashSet<string>(["X1", "C1"]);
        testFormula.GetVariables();
        Assert.IsTrue(testSet.SetEquals(testFormula.GetVariables()));
    }

    [TestMethod]
    public void FormulaGetVariables_OneVariable_Valid()
    {
        Formula testFormula = new Formula("3*x1+1");
        HashSet<string> testSet = new HashSet<string>(["X1"]);
        testFormula.GetVariables();
        Assert.IsTrue(testSet.SetEquals(testFormula.GetVariables()));

    }
    
    // Equals tests
    [TestMethod]
    public void FormulaEquals_SameAsToStringNumbers_Valid()
    {
        Formula testFormula = new Formula("1.0000+2e4+2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.IsTrue(testFormula.Equals(testFormula2));
    }

    [TestMethod]
    public void FormulaEquals_SameAsToStringSpaces_Valid()
    {
        Formula testFormula = new Formula("1 + 1");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.IsTrue(testFormula.Equals(testFormula2));
    }

    [TestMethod]
    public void FormulaEquals_SameAsToStringMixedCaseString_Valid()
    {
        Formula testFormula = new Formula("xXx1+cc1+CC2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.IsTrue(testFormula.Equals(testFormula2));
    }
    
    [TestMethod]
    public void FormulaEquals_NullObject_Invalid()
    {
        Formula testFormula = new Formula("1+1");
        Assert.IsFalse(testFormula.Equals(null));
    }
    
    [TestMethod]
    public void FormulaEquals_ObjectObject_Invalid()
    {
        Formula testFormula = new Formula("1+1");
        object obj = new object();
        Assert.IsFalse(testFormula.Equals(obj));
    }
    
    [TestMethod]
    public void FormulaEquals_UnequalFormula_InValid()
    {
        Formula testFormula = new Formula("1+1");
        Formula testFormula2 = new Formula("2+2");
        Assert.IsFalse(testFormula.Equals(testFormula2));
    }
    
    // == Tests
    [TestMethod]
    public void FormulaEqOp_SameAsEqualsNumbers_Valid()
    {
        Formula testFormula = new Formula("1.0000+2e4+2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreEqual(testFormula.Equals(testFormula2), (testFormula == testFormula2));
    }

    [TestMethod]
    public void FormulaEqOp_SameAsEqualsSpaces_Valid()
    {
        Formula testFormula = new Formula("1 + 1");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreEqual(testFormula.Equals(testFormula2), (testFormula == testFormula2));
    }

    [TestMethod]
    public void FormulaEqOp_SameAsEqualsMixedCaseString_Valid()
    {
        Formula testFormula = new Formula("xXx1+cc1+CC2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreEqual(testFormula.Equals(testFormula2), (testFormula == testFormula2));
    }
    
    [TestMethod]
    public void FormulaEqOp_SameAsEqualsNullObject_Invalid()
    {
        Formula testFormula = new Formula("1+1");
        Assert.AreEqual(testFormula.Equals(null), testFormula == null);
    }
    
    [TestMethod]
    public void FormulaEqOp_SameAsEqualsObjectObject_Invalid()
    {
        Formula testFormula = new Formula("1+1");
        object obj = new object();
        Assert.AreEqual(testFormula.Equals(obj), testFormula == obj);
    }
    
    [TestMethod]
    public void FormulaEqOp_SameAsEqualsUnequalFormula_InValid()
    {
        Formula testFormula = new Formula("1+1");
        Formula testFormula2 = new Formula("2+2");
        Assert.AreEqual(testFormula.Equals(testFormula2), testFormula == testFormula2);
    }
    
    // != tests
    [TestMethod]
    public void FormulaNotEqOp_NotSameAsEqualsNumbers_Valid()
    {
        Formula testFormula = new Formula("1.0000+2e4+2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreNotEqual(testFormula.Equals(testFormula2), (testFormula != testFormula2));
    }

    [TestMethod]
    public void FormulaNotEqOp_NotSameAsEqualsSpaces_Valid()
    {
        Formula testFormula = new Formula("1 + 1");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreNotEqual(testFormula.Equals(testFormula2), (testFormula != testFormula2));
    }

    [TestMethod]
    public void FormulaNotEqOp_NotSameAsEqualsMixedCaseString_Valid()
    {
        Formula testFormula = new Formula("xXx1+cc1+CC2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreNotEqual(testFormula.Equals(testFormula2), (testFormula != testFormula2));
    }
    
    [TestMethod]
    public void FormulaNotEqOp_SameAsEqualsNullObject_Invalid()
    {
        Formula testFormula = new Formula("1+1");
        Assert.AreEqual(!testFormula.Equals(null), testFormula != null);
    }
    
    [TestMethod]
    public void FormulaNotEqOp_SameAsEqualsObjectObject_Invalid()
    {
        Formula testFormula = new Formula("1+1");
        object obj = new object();
        Assert.AreEqual(!testFormula.Equals(obj), testFormula != obj);
    }
    
    [TestMethod]
    public void FormulaNotEqOp_SameAsEqualsUnequalFormula_InValid()
    {
        Formula testFormula = new Formula("1+1");
        Formula testFormula2 = new Formula("2+2");
        Assert.AreEqual(!testFormula.Equals(testFormula2), testFormula != testFormula2);
    }
    
    // GetHashCode tests
    [TestMethod]
    public void FormulaGetHashCode_ReturnsInt_Valid()
    {
        Formula testFormula = new Formula("1+2");
        object hashCode = testFormula.GetHashCode();
        Assert.AreEqual(hashCode.GetType(), typeof(int));
    }
    
    [TestMethod]
    public void FormulaGetHashCode_EqualFormulasNumbers_Valid()
    {
        Formula testFormula = new Formula("1.0000+2e4+2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreEqual(testFormula.GetHashCode(), testFormula2.GetHashCode());
    }

    [TestMethod]
    public void FormulaGetHashCode_EqualFormulasSpaces_Valid()
    {
        Formula testFormula = new Formula("1 + 1");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreEqual(testFormula.GetHashCode(), testFormula2.GetHashCode());
    }

    [TestMethod]
    public void FormulaGetHashCode_EqualFormulasMixedCaseString_Valid()
    {
        Formula testFormula = new Formula("xXx1+cc1+CC2");
        Formula testFormula2 = new Formula(testFormula.ToString());
        Assert.AreEqual(testFormula.GetHashCode(), testFormula2.GetHashCode());
    }
    
    [TestMethod]
    public void FormulaGetHashCode_NotEqualFormulasStressTest_Valid()
    {
        int equalities = 0;
        List<string> operators = new List<string>(["+", "-", "/", "*"]);

        for (int i = 0; i <= 1000; i++)
        {
            Formula testFormula = new Formula(i + operators[i%4] + (i*2));
            Formula testFormula2 = new Formula((i*3) + operators[(i+1)%4] + (i*5));
            if (testFormula.GetHashCode() == testFormula2.GetHashCode())
            {
                equalities++;
            }
        }
        Assert.IsLessThan(2, equalities, "HashCode function produces ints that aren't unique enough");
    }

    // FormulaError tests
    [TestMethod]
    public void FormulaFormulaError_Constructor_Valid()
    {
        _ = new FormulaError("Placeholder");
    }
    
    [TestMethod]
    public void FormulaFormulaError_EmptyConstructor_Valid()
    {
        _ = new FormulaError(string.Empty);
    }
    
    [TestMethod]
    public void FormulaFormulaError_NotException_Valid()
    {
        FormulaError error = new FormulaError("Placeholder");
        Assert.IsFalse(error is Exception);
    }
    
    [TestMethod]
    public void FormulaFormulaError_StringGetter_Valid()
    {
        FormulaError error = new FormulaError("Placeholder");
        Assert.AreEqual("Placeholder", error.Reason);
    }
    
    // Lookup tests
    [TestMethod]
    public void FormulaLookDelegate_Works_Valid()
    {
        double TestFunc(string x)
        {
            double testNum = 1.43;
            return testNum;
        }

        Lookup _ = TestFunc;
    }
    
    // Evaluate tests
    private double TestLookup(string variableName)
    {
        switch (variableName)
        {
            case "A1":
                return 3;
            case "B2":
                return 4.5;
            case "C3":
                return 5.2323;
            default:
                throw new ArgumentException("Bad Variable");
        }
    }
    
    [TestMethod]
    public void FormulaEvaluate_ReturnsDouble_Valid()
    {
        Formula testFormula = new Formula("1+1");
        object result = testFormula.Evaluate(TestLookup);
        Assert.AreEqual(typeof(double), result.GetType());
    }
    
    [TestMethod]
    public void FormulaEvaluate_BadVariable_Invalid()
    {
        Formula testFormula = new Formula("1+D1");
        object result = testFormula.Evaluate(TestLookup);
        Assert.AreEqual(typeof(FormulaError), result.GetType());
    }
    
    [TestMethod]
    public void FormulaEvaluate_DivByZero_Invalid()
    {
        Formula testFormula = new Formula("1/0");
        object result = testFormula.Evaluate(TestLookup);
        Debug.WriteLine(result.ToString());
        Assert.AreEqual(typeof(FormulaError), result.GetType());
    }
    
    [TestMethod]
    public void FormulaEvaluate_DeeperDivByZero_Invalid()
    {
        Formula testFormula = new Formula("1/(0+0)");
        object result = testFormula.Evaluate(TestLookup);
        Debug.WriteLine(result.ToString());
        Assert.AreEqual(typeof(FormulaError), result.GetType());
    }
    
    [TestMethod]
    public void FormulaEvaluate_OrderOfOperationsWithoutVariable_Valid()
    {
        Formula testFormula = new Formula("1+2/3-4*(9-2)");
        object result = testFormula.Evaluate(TestLookup);
        Assert.AreEqual(-26.333333333, ((double) result), 1e-9);
    }
    
    [TestMethod]
    public void FormulaEvaluate_OrderOfOperationsWithVariables_Valid()
    {
        Formula testFormula = new Formula("b2+2/3-4*(9-A1)");
        object result = testFormula.Evaluate(TestLookup);
        Assert.AreEqual(-18.833333333, ((double) result), 1e-9);
    }
    
    [TestMethod]
    public void FormulaEvaluate_SingleToken_Valid()
    {
        Formula testFormula = new Formula("1");
        object result = testFormula.Evaluate(TestLookup);
        Assert.AreEqual(1, ((double) result), 1e-9);
    }
    
    // Stress Tests
    [TestMethod]
    [Timeout(2000)]
    public void FormulaEvaluate_EfficiencyStressTest1_Valid()
    {
        List<string> variables = new List<string>(["A1", "B2", "C3"]);
        List<string> operators = new List<string>(["+", "-", "*", "/"]);
        List<Formula> formulas = new List<Formula>();

        for (int i = 0; i < 1000; i++)
        {
            formulas.Add(new Formula(variables[i%3]+operators[i%4]+i));
            formulas.Add(new Formula(i/7+operators[i%4]+"("+i*2+operators[i*2%4]+i/3+")"));
        }
        
        foreach (Formula formula in formulas)
        {
            _ = formula.Evaluate(TestLookup);
        }
    }
}