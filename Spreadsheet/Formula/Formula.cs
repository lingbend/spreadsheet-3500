// <summary>
//   <para>
//     This code is provided to start your assignment.  It was written
//     by Profs Joe, Danny, Jim, and Travis.  You should keep this attribution
//     at the top of your code where you have your header comment, along
//     with any other required information.
//   </para>
//   <para>
//     This code was fleshed out by Benjamin Lingwall.
//   </para>
// <copyright file="Formula_PS4.cs" company="UofU-CS3500">
// Copyright (c) 2025 UofU-CS3500. All rights reserved.
// </copyright>
// <authors>
//   Solution by: Joe Zachary, Daniel Kopta, Jim de St. Germain, Travis Martin
// </authors>
// </summary>

namespace Formula;

using System.Text.RegularExpressions;

/// <summary>
///   <para>
///     This class represents formulas written in standard infix notation using standard precedence
///     rules.  The allowed symbols are non-negative numbers written using double-precision
///     floating-point syntax; variables that consist of one or more letters followed by
///     one or more numbers; parentheses; and the four operator symbols +, -, *, and /.
///   </para>
///   <para>
///     Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
///     a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable;
///     and "x 23" consists of a variable "x" and a number "23".  Otherwise, spaces are to be removed.
///   </para>
///   <para>
///     This class contains the following functionality:
///   </para>
///   <list type="bullet">
///     <item>
///        Formula Constructor which checks the syntax of a formula, using the subclasses Token and SyntaxRules.
///     </item>
///     <item>
///        Get Variables
///     </item>
///     <item>
///        ToString
///     </item>
///     <item>
///         IsVar
///     </item>
///     <item>
///         GetTokenObjects
///     </item>
///     <item>
///         NormalizeTokens
///     </item>
///     <item>
///         CheckSyntaxRules
///     </item>
///     <item>
///         GetTokenStrings
///     </item>
///     <item>
///         Class Token
///     </item>
///     <item>
///         Class SyntaxRules
///     </item>
///   </list>
/// </summary>
public class Formula
{
    /// <summary>
    ///   All variables are letters followed by numbers.  This pattern
    ///   represents valid variable name strings.
    /// </summary>
    private const string VariableRegExPattern = @"[a-zA-Z]+\d+";

    /// <summary>
    ///   This variable stores each token from the formula as strings in their original order.
    /// </summary>
    private readonly List<string> _cleanOrderedStringTokens;
    
    /// <summary>
    ///   This variable stores each token from the formula as <see cref="Token"/> class objects in the order they were
    ///   in the original string.
    /// </summary>
    private readonly List<Token> _cleanOrderedObjTokens;
    
    /// <summary>
    ///   This variable stores canonical variables as strings so the GetVariables method only needs to build
    ///   it once.
    /// </summary>
    private HashSet<string> _cleanVariables = new HashSet<string>();

        
    /// <summary>
    ///   This variable stores the canonical string form of the <see cref="Formula"/>, such that it can be used
    ///   to reconstruct it, has no spaces, and has all letters capitalized.
    /// </summary>
    private readonly string _canonicalStringRepr;

    /// <summary>
    ///   Initializes a new instance of the <see cref="Formula"/> class.
    ///   <para>
    ///     Creates a Formula from a string that consists of an infix expression written as
    ///     described in the class comment.  If the expression is syntactically incorrect,
    ///     throws a FormulaFormatException with an explanatory Message.  See <see cref="SyntaxRules"/>
    ///     for the specific syntax rules.
    ///   </para>
    ///   <para>
    ///     Also normalizes tokens and stores as string and <see cref="Token"/> class objects,
    ///     as well as a canonical string representation.
    ///   </para>
    ///   <para>
    ///     Non-Exhaustive Example Errors:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///        Invalid variable name, e.g., x, x1x  (Note: x1 is valid, but would be normalized to X1)
    ///     </item>
    ///     <item>
    ///        Empty formula, e.g., string.Empty
    ///     </item>
    ///     <item>
    ///        Mismatched Parentheses, e.g., "(("
    ///     </item>
    ///     <item>
    ///        Invalid Following Rule, e.g., "2x+5"
    ///     </item>
    ///   </list>
    /// </summary>
    /// <param name="formula"> The string representation of the formula to be created.</param>
    public Formula( string formula )
    {
        List<string> tokens = GetTokenStrings(formula);
        _cleanOrderedStringTokens = NormalizeTokens(tokens);
        _cleanOrderedObjTokens = GetTokenObjects(_cleanOrderedStringTokens);
        _canonicalStringRepr = string.Concat(_cleanOrderedStringTokens);
        
        // Gets a list of rule checking delegate methods of the form: List<Token> >>> string.Empty or string (if error) 
        List<SyntaxRules.SyntaxRule> syntaxRules = SyntaxRules.Get();
        
        // Makes a list of error strings (if any) triggered by checking the tokens with the rule methods
        List<string> ruleResults = CheckSyntaxRules(_cleanOrderedObjTokens, syntaxRules);
        
        if (ruleResults.Count >= 1)
        {
            string message = string.Join(" ", ruleResults);
            throw new FormulaFormatException(message);
        }
    }

    /// <summary>
    ///   This method transforms a list of string tokens into a returned list of <see cref="Token"/> class objects
    ///   in the same order.
    /// </summary>
    /// <param name="stringTokens"> An ordered list of string tokens </param>
    private List<Token> GetTokenObjects(List<string> stringTokens)
    {
        List<Token> objectTokens = new List<Token>();
        foreach (string token in stringTokens)
        {
            Token newToken = new Token(token);
            objectTokens.Add(newToken);
        }

        return objectTokens;
    }
    
    /// <summary>
    ///   This method transforms a list of string tokens into a returned list of normalized string tokens such that 
    ///   they have all letters capitalized and all numbers are normalized using double.TryParse and double.ToString().
    /// </summary>
    /// <param name="oldTokens"> An ordered list of un-normalized string tokens </param>
    /// <returns> a list of normalized string tokens </returns>
    private List<string> NormalizeTokens(List<string> oldTokens)
    {
        List<string> newTokens = [];
        foreach (string token in oldTokens)
        {
            if (double.TryParse(token, out double numberToken))
            {
                newTokens.Add(numberToken.ToString());
            }
            else
            {
                newTokens.Add(token.ToUpper());
            }
        }
        
        return newTokens;
    }

    /// <summary>
    ///   This method transforms a list of string tokens into a returned list of normalized string tokens such that 
    ///   they have all letters capitalized.
    /// </summary>
    /// <param name="orderedObjTokens"> An ordered list of <see cref="Token"/> class objects </param>
    /// <param name="syntaxRules">
    ///   A list of delegates taking a List of <see cref="Token"/> class objects and returning
    ///   string.Empty or string (if there is an error)
    /// </param>
    /// <returns> a list of strings containing error messages (if any) </returns>
    private List<string> CheckSyntaxRules(List<Token> orderedObjTokens, List<SyntaxRules.SyntaxRule> syntaxRules)
    {
        List<string> results = [];

        foreach (SyntaxRules.SyntaxRule rule in syntaxRules)
        {
            string returnedMessage = rule(orderedObjTokens);
            if (returnedMessage != string.Empty)
            {
                results.Add(returnedMessage);
            }
        }

        return results;
    }

    /// <summary>
    ///   <para>
    ///     Returns a set of all the variables in the formula. Creates a new set if none has been created or
    ///     defaults to the old set if it has already been created for the formula.
    ///   </para>
    ///   <remarks>
    ///     Important: no variable should appear more than once in the returned set, even
    ///     if it is used more than once in the Formula.
	///     Variables are be returned in canonical form, having all letters converted
	///     to uppercase.
    ///   </remarks>
    ///   <list type="bullet">
    ///     <item>new("x1+y1*z1").GetVariables() should return a set containing "X1", "Y1", and "Z1".</item>
    ///     <item>new("x1+X1"   ).GetVariables() should return a set containing "X1".</item>
    ///   </list>
    /// </summary>
    /// <returns> the set of variables (string names) representing the variables referenced by the formula. </returns>
    public ISet<string> GetVariables( )
    {
        if (_cleanVariables.Count >= 1)
        {
            return _cleanVariables;
        }

        HashSet<string> cleanVariables = new HashSet<string>();

        foreach (string token in _cleanOrderedStringTokens)
        {
            if (IsVar(token))
            {
                cleanVariables.Add(token);
            }
        }

        _cleanVariables = cleanVariables;
        
        return _cleanVariables;
    }

    /// <summary>
    ///   <para>
    ///     Returns a string representation of a canonical form of the formula.
    ///   </para>
    ///   <para>
    ///     The string will contain no spaces.
    ///   </para>
    ///   <para>
    ///     If the string is passed to the Formula constructor, the new Formula f
    ///     will be such that this.ToString() == f.ToString().
    ///   </para>
    ///   <para>
    ///     All the variable and number tokens in the string will be normalized.
    ///     For numbers, this means that the original string token is converted to
    ///     a number using double.Parse or double.TryParse, then converted back to a
    ///     string using double.ToString.
    ///     For variables, this means all letters are uppercased.
    ///   </para>
    ///   <para>
    ///       For example:
    ///   </para>
    ///   <code>
    ///       new("x1 + Y1").ToString() should return "X1+Y1"
    ///       new("x1 + 5.0000").ToString() should return "X1+5".
    ///   </code>
    ///   <para>
    ///     This method executes in O(1) time. In other words, it returns the canonical string that has already been
    ///     created during the <see cref="Formula"/> class object's construction.
    ///   </para>
    /// </summary>
    /// <returns>
    ///   A canonical version (string) of the formula. All "equal" formulas
    ///   should have the same value here.
    /// </returns>
    public override string ToString( )
    {
        return _canonicalStringRepr;
    }

    /// <summary>
    ///   Reports whether "token" is a variable.  It must be one or more letters
    ///   followed by one or more numbers.
    /// </summary>
    /// <param name="token"> A token that may be a variable. </param>
    /// <returns> true if the string matches the requirements, e.g., A1 or a1. </returns>
    private static bool IsVar( string token )
    {
        // notice the use of ^ and $ to denote that the entire string being matched is just the variable
        string standaloneVarPattern = $"^{VariableRegExPattern}$";
        return Regex.IsMatch( token, standaloneVarPattern );
    }

    /// <summary>
    ///   <para>
    ///     Given an expression, enumerates the tokens that compose it.
    ///   </para>
    ///   <para>
    ///     Tokens returned are:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>left paren</item>
    ///     <item>right paren</item>
    ///     <item>one of the four operator symbols</item>
    ///     <item>a string consisting of one or more letters followed by one or more numbers</item>
    ///     <item>a double literal</item>
    ///     <item>and anything that doesn't match one of the above patterns</item>
    ///   </list>
    ///   <para>
    ///     There are no empty tokens; white space is ignored (except to separate other tokens).
    ///   </para>
    /// </summary>
    /// <param name="formula"> A string representing an infix formula such as 1*B1/3.0. </param>
    /// <returns> The ordered list of tokens in the formula. </returns>
    private static List<string> GetTokenStrings( string formula )
    {
        List<string> results = [];

        string lpPattern = @"\(";
        string rpPattern = @"\)";
        string opPattern = @"[\+\-*/]";
        string doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
        string spacePattern = @"\s+";

        // Overall pattern
        string pattern = string.Format(
                                        "({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
                                        lpPattern,
                                        rpPattern,
                                        opPattern,
                                        VariableRegExPattern,
                                        doublePattern,
                                        spacePattern);

        // Enumerate matching tokens that don't consist solely of white space.
        foreach ( string s in Regex.Split( formula, pattern, RegexOptions.IgnorePatternWhitespace ) )
        {
            if ( !Regex.IsMatch( s, @"^\s*$", RegexOptions.Singleline ) )
            {
                results.Add(s);
            }
        }

        return results;
    }
    
    /// <summary>
    ///   <para>
    ///     Reports whether f1 == f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are the same.</returns>
    public static bool operator ==( Formula f1, Formula f2 )
    {
        return f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Reports whether f1 != f2, using the notion of equality from the <see cref="Equals"/> method.
    ///   </para>
    /// </summary>
    /// <param name="f1"> The first of two formula objects. </param>
    /// <param name="f2"> The second of two formula objects. </param>
    /// <returns> true if the two formulas are not equal to each other.</returns>
    public static bool operator !=( Formula f1, Formula f2 )
    {
        return !f1.Equals(f2);
    }

    /// <summary>
    ///   <para>
    ///     Determines if two formula objects represent the same formula.
    ///   </para>
    ///   <para>
    ///     By definition, if the parameter is null or does not reference
    ///     a Formula Object then return false.
    ///   </para>
    ///   <para>
    ///     Two Formulas are considered equal if their canonical string representations
    ///     (as defined by ToString) are equal.
    ///   </para>
    /// </summary>
    /// <param name="obj"> The other object.</param>
    /// <returns>
    ///   True if the two objects represent the same formula.
    /// </returns>
    public override bool Equals( object? obj )
    {
        if (obj == null || obj.GetType() != typeof(Formula))
        {
            return false;
        }
        else if (this.ToString() == ((Formula) obj).ToString())
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    /// <summary>
    ///   <para>
    ///     Evaluates this Formula, using the lookup delegate to determine the values of
    ///     variables.
    ///   </para>
    ///   <remarks>
    ///     When the lookup method is called, it will always be passed a normalized (capitalized)
    ///     variable name.  The lookup method will throw an ArgumentException if there is
    ///     not a definition for that variable token.
    ///   </remarks>
    ///   <para>
    ///     If no undefined variables or divisions by zero are encountered when evaluating
    ///     this Formula, the numeric value of the formula is returned.  Otherwise, a
    ///     FormulaError is returned (with a meaningful explanation as the Reason property).
    ///   </para>
    ///   <para>
    ///     This method should never throw an exception.
    ///   </para>
    /// </summary>
    /// <param name="lookup">
    ///   <para>
    ///     Given a variable symbol as its parameter, lookup returns the variable's value
    ///     (if it has one) or throws an ArgumentException (otherwise).  This method will expect
    ///     variable names to be normalized.
    ///   </para>
    /// </param>
    /// <returns> Either a double or a FormulaError, based on evaluating the formula.</returns>
    public object Evaluate( Lookup lookup )
    {
        Stack<Token> valueStack = new Stack<Token>();
        Stack<Token> operatorStack = new Stack<Token>();

        for (int i = 0; i < _cleanOrderedObjTokens.Count; i++)
        {
            Token token = _cleanOrderedObjTokens[i];
            Token.Type tokenType = token.TokenType;
            string tokenContents = token.Contents;

            if (tokenType == Token.Type.Variable)
            {
                if (UnpackVariable(lookup, ref token, out FormulaError err))
                {
                    tokenType = token.TokenType;
                    tokenContents = token.Contents;
                }
                else
                {
                    return err;
                }
            }
            
            if (tokenType == Token.Type.Number)
            {
                if (operatorStack.TryPeek(out Token? top) && top.TokenType == Token.Type.Operate &&
                    (top.Contents == "*" || top.Contents == "/"))
                {
                    Token num = valueStack.Pop();
                    Token op = operatorStack.Pop();
                    if (CheckDivideByZero(op, token))
                    {
                        return new FormulaError("Divide by Zero Error");
                    }
                    Token result = Token.Operate(num, op, token);
                    valueStack.Push(result);
                }
                else
                {
                    valueStack.Push(token);
                }
            }
            else if (tokenType == Token.Type.Operate && (tokenContents == "+" || tokenContents == "-"))
            {
                if (operatorStack.TryPeek(out Token? top) && top.TokenType == Token.Type.Operate &&
                    (top.Contents == "+" || top.Contents == "-"))
                {
                    TopOpTop2Vals(ref valueStack, ref operatorStack);
                }

                operatorStack.Push(token);
            }
            else if (tokenType == Token.Type.Operate || tokenType == Token.Type.OpenParen)
            {
                operatorStack.Push(token);
            }
            else if (tokenType == Token.Type.CloseParen)
            {

                if (operatorStack.TryPeek(out Token? top) && top.TokenType == Token.Type.Operate &&
                    (top.Contents == "+" || top.Contents == "-"))
                {
                    TopOpTop2Vals(ref valueStack, ref operatorStack);
                }
                _ = operatorStack.Pop();
                if (operatorStack.TryPeek(out Token? top2) && top2.TokenType == Token.Type.Operate &&
                    (top2.Contents == "*" || top2.Contents == "/"))
                {
                    Token num1 = valueStack.Pop();
                    Token num2 = valueStack.Pop();
                    Token op = operatorStack.Pop();
                    if (CheckDivideByZero(op, num1))
                    {
                        return new FormulaError("Divide by Zero Error");
                    }
                    Token result = Token.Operate(num2, op, num1);
                    valueStack.Push(result);
                }
            }
        }
        
        if (operatorStack.Count != 0)
        {
            TopOpTop2Vals(ref valueStack, ref operatorStack);
        }
        return double.Parse(valueStack.Pop().Contents);
    }

    /// <summary>
    ///   <para>
    ///     Checks if a divisor is a "/" Token object and number is "0" Token object - ie. dividing by 0.
    ///   </para>
    /// </summary>
    /// <param name="op"> A token representing an operator </param>
    /// <param name="divisor"> A token representing a divisor </param>
    /// <returns> A boolean of whether the expression is dividing by 0 </returns>
    private bool CheckDivideByZero(Token op, Token divisor)
    {
        if (op.Contents == "/" && divisor.Contents == "0")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    ///   <para>
    ///     Uses the lookup function to create a new token corresponding to the variables number value
    ///     or if the lookup throws an error, creates a FormulError object.
    ///   </para>
    /// </summary>
    /// <param name="lookup"> A delegate of the the Lookup </param>
    /// <param name="token"> The token representing the variable </param>
    /// <param name="err"> a variable for "returning" a FormulaError object </param>
    /// <returns> A boolean of whether the variable lookup was successful </returns>
    private bool UnpackVariable(Lookup lookup, ref Token token, out FormulaError err)
    {
        try
        { 
            token = new Token(lookup(((Token)token).Contents).ToString());
            err = new FormulaError(String.Empty);
            return true;
        }
        catch (ArgumentException)
        {
            err = new FormulaError("Variable Lookup Error");
            return false;
        }
    }

    /// <summary>
    ///   <para>
    ///     Performs the operation of the top operation Token on the top 2 value Tokens and stores the result as a
    ///     Token on the value stack.
    ///   </para>
    /// </summary>
    /// <param name="valueStack"> A reference to the stack of values Tokens </param>
    /// <param name="operatorStack"> A reference to the stack of operator Tokens </param>
    private void TopOpTop2Vals(ref Stack<Token> valueStack, ref Stack<Token> operatorStack)
    {
        Token num1 = valueStack.Pop();
        Token num2 = valueStack.Pop();
        Token op = operatorStack.Pop();
        valueStack.Push(Token.Operate(num2, op, num1));
    }

    /// <summary>
    ///   <para>
    ///     Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
    ///     case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two
    ///     randomly-generated unequal Formulas have the same hash code should be miniscule.
    ///   </para>
    /// </summary>
    /// <returns> The hashcode for the object. </returns>
    public override int GetHashCode( )
    {
        return _canonicalStringRepr.GetHashCode();
    }
    
    
    /// <summary>
    ///   <para>
    ///     This class represents an individual token of a formula written in standard infix notation.
    ///     It identifies tokens as number, variables, opening parenthesis, closing parenthesis, operators, or invalid.
    ///   </para>
    ///   <para>
    ///     This class contains the following functionality:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///        <see cref="Token"/> Constructor which detects and stores the type of token and stores the contents.
    ///     </item>
    ///     <item>
    ///        GetTokenType
    ///     </item>
    ///     <item>
    ///        Getter for TokenType
    ///     </item>
    ///     <item>
    ///         Getter for Contents
    ///     </item>
    ///   </list>
    /// </summary>
    private class Token
    {
        
        /// <summary>
        ///   This enum is used to quickly identify what kind a <see cref="Token"/> is.
        /// </summary>
        public enum Type
        {
            OpenParen,
            CloseParen,
            Operate,
            Variable,
            Number,
            Invalid
        }
    
        /// <summary>
        ///   This variable stores the <see cref="Type"/> value for the <see cref="Token"/>.
        /// </summary>
        private readonly Type _type;
        
        /// <summary>
        ///   This variable stores the string value for the <see cref="Token"/>.
        /// </summary>
        private readonly string _contents;

        /// <summary>
        ///   This parameter is used as a getter for the private <see cref="_type"/> variable.
        /// </summary>
        public Type TokenType { get; private set; }
        
        /// <summary>
        ///   This parameter is used as a getter for the private <see cref="_contents"/> variable.
        /// </summary>
        public string Contents { get; private set; }
        
        /// <summary>
        ///   Initializes a new instance of the <see cref="Token"/> class.
        ///   <para>
        ///     Creates a Token from a string that consists of an infix token written as
        ///     described previously.  If the token is unrecognized it is labeled invalid. See <see cref="Type"/> for
        ///     specific token types.
        ///   </para>
        /// </summary>
        /// <param name="input"> The string representation of the token </param>
        public Token(string input)
        {
            _contents = input;
            _type = GetTokenType(input);
            TokenType = _type;
            Contents = _contents;
        }

        /// <summary>
        ///   Detects the <see cref="Type"/> of the string token (see <see cref="Type"/>).
        /// </summary>
        /// <param name="input"> The string representation of the token </param>
        /// <returns> a <see cref="Type"/> corresponding the string </returns>
        private Type GetTokenType(string input)
        {
            if (input == "(")
            {
                return Type.OpenParen;
            }
            if (input == ")")
            {
                return Type.CloseParen;
            }
            if ("+-/*".Contains(input) && input.Length == 1)
            {
                return Type.Operate;
            }
            if (IsVar(input))
            {
                return Type.Variable;
            }
            if (double.TryParse(input, out _))
            {
                return Type.Number;
            }
            return Type.Invalid;
        }

        /// <summary>
        ///   Detects the type of operation between Tokens and returns the result of that operation.
        /// </summary>
        /// <param name="token1"> The first number Token</param>
        /// <param name="op"> An operator Token</param>
        /// <param name="token2"> The second number Token</param>
        /// <returns> a Token object corresponding to the operations result </returns>
        public static Token Operate(Token token1, Token op, Token token2)
        {
            switch (op.Contents)
            {
                case "+":
                    return new Token((double.Parse(token1.Contents) + double.Parse(token2.Contents))
                        .ToString());
                case "-":
                    return new Token((double.Parse(token1.Contents) - double.Parse(token2.Contents))
                        .ToString());
                case "*":
                    return new Token((double.Parse(token1.Contents) * double.Parse(token2.Contents))
                        .ToString());
                default:
                    return new Token((double.Parse(token1.Contents) / double.Parse(token2.Contents))
                        .ToString());
            }    
        }

    }
    /// <summary>
    ///   <para>
    ///     This static class contains the individual tests of a Formula's validity according to standard infix notation.
    ///     These are represented using <see cref="SyntaxRule"/> delegates that take in lists of
    ///     <see cref="Token"/> objects and return an empty string if the test passes and
    ///     a non-empty string containing an error message otherwise. 
    ///   </para>
    ///   <para>
    ///     This class contains the following functionality:
    ///   </para>
    ///   <list type="bullet">
    ///     <item>
    ///         Get
    ///     </item>
    ///     <item>
    ///        OneTokenRule
    ///     </item>
    ///     <item>
    ///        ValidTokenRule
    ///     </item>
    ///     <item>
    ///         ClosingParenRule
    ///     </item>
    ///     <item>
    ///         BalancedParenRule
    ///     </item>
    ///     <item>
    ///         FirstTokenRule
    ///     </item>
    ///     <item>
    ///         LastTokenRule
    ///     </item>
    ///     <item>
    ///         ParenthesisOperatorFollowingRule
    ///     </item>
    ///     <item>
    ///         ExtraFollowingRule
    ///     </item>
    ///   </list>
    /// </summary>
    static class SyntaxRules
    {
        /// <summary>
        ///   This is the delegate type for syntax rules. It takes in a list of <see cref="Token"/> and
        ///   returns a string.
        /// </summary>
        public delegate string SyntaxRule(List<Token> tokens);
        
        /// <summary>
        ///   This is an index of the <see cref="SyntaxRule"/> delegates for syntax checking.
        /// </summary>
        private static readonly List<SyntaxRule> RuleTestIndex = [OneTokenRule, ValidTokenRule, ClosingParenRule,
            BalancedParenRule, FirstTokenRule, LastTokenRule, ParenthesisOperatorFollowingRule, ExtraFollowingRule];
        
        /// <summary>
        ///   This method is a getter for the variable <see cref="RuleTestIndex"/>
        /// </summary>
        /// <returns> a list of <see cref="SyntaxRule"/> delegates </returns>
        public static List<SyntaxRule> Get()
        {
            return RuleTestIndex;
        }

        /// <summary>
        ///   This method tests the rule that there must be at least 1 token.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> throws a FormulaFormatException if the test fails </returns>
        private static string OneTokenRule(List<Token> tokens)
        {
            if (tokens.Count == 0)
            {
                throw new FormulaFormatException("There must be at least one token.");
            }
            return string.Empty;
        }

        /// <summary>
        ///   This method tests the rule that the only valid tokens are: (, ), +, -, *, /, variables, and numbers.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string ValidTokenRule(List<Token> tokens)
        {
            List<string> invalidTokens = new List<string>();
            
            foreach (Token token in tokens)
            {
                if (token.TokenType == Token.Type.Invalid)
                {
                    invalidTokens.Add(token.Contents);
                }
            }

            if (invalidTokens.Count >= 1)
            {
                return "The tokens: " + string.Join(" ", invalidTokens) + " are invalid.";
            }
            
            return string.Empty;
        }

        /// <summary>
        ///   This method tests the rule that there must never be more closing parentheses than opening ones when reading
        ///   left to right.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string ClosingParenRule(List<Token> tokens)
        {
            int openingParens = 0;
            int closingParens = 0;
            int index = 0;

            foreach (Token token in tokens)
            {
                index++;
                if (token.TokenType == Token.Type.OpenParen)
                {
                    openingParens++;
                }
                else if (token.TokenType == Token.Type.CloseParen)
                {
                    closingParens++;
                }

                if (closingParens > openingParens)
                {
                    return "Too many closing parenthesis before opening parenthesis were detected at character: " +
                           index;
                }
            }

            return string.Empty;
        }

        /// <summary>
        ///   This method tests the rule that there must be the same number of opening and closing parentheses.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string BalancedParenRule(List<Token> tokens)
        {
            int openingParens = 0;
            int closingParens = 0;

            foreach (Token token in tokens)
            {
                if (token.TokenType == Token.Type.OpenParen)
                {
                    openingParens++;
                }
                else if (token.TokenType == Token.Type.CloseParen)
                {
                    closingParens++;
                }
            }

            if (closingParens > openingParens)
            {
                return "More closing parenthesis than opening detected.";
            }
            if (closingParens < openingParens)
            {
                return "More opening parenthesis than closing detected.";  
            }

            return string.Empty;
        }

        /// <summary>
        ///   This method tests the rule that the first token must be a number, variable, or opening parenthesis.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string FirstTokenRule(List<Token> tokens)
        {
            Token firstToken = tokens[0];
            Token.Type tokenType = firstToken.TokenType;
            
            if (tokenType != Token.Type.OpenParen && tokenType != Token.Type.Number
                                                          && tokenType != Token.Type.Variable)
            {
                return "The token " + firstToken.Contents + " is the incorrect type for a first token.";
            }

            return string.Empty;
        }
        
        /// <summary>
        ///   This method tests the rule that the last token must be a number, variable, or closing parenthesis.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string LastTokenRule(List<Token> tokens)
        {
            Token lastToken = tokens[^1];
            Token.Type tokenType = lastToken.TokenType;

            
            if (tokenType != Token.Type.CloseParen && tokenType != Token.Type.Number
                                                           && tokenType != Token.Type.Variable)
            {
                return "The token " + lastToken.Contents + " is the incorrect type for a last token.";
            }

            return string.Empty;
        }

        /// <summary>
        ///   This method tests the rule that opening parentheses and operators must be followed only by
        ///   a number, variable, or opening parenthesis.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string ParenthesisOperatorFollowingRule(List<Token> tokens)
        {
            int secondIndex = 1;

            while (secondIndex < tokens.Count)
            {
                Token firstToken = tokens[secondIndex - 1];
                Token secondToken = tokens[secondIndex];
                secondIndex++;

                if ((firstToken.TokenType == Token.Type.OpenParen || firstToken.TokenType == Token.Type.Operate)
                    && (secondToken.TokenType != Token.Type.OpenParen && secondToken.TokenType != Token.Type.Number
                                                                         && secondToken.TokenType != Token.Type.Variable))
                {
                    return "The wrong character: " + secondToken.Contents +
                        ", following a " + firstToken.Contents + " was detected at index " + (secondIndex - 1);
                }
            }

            return string.Empty;
        }
        
        /// <summary>
        ///   This method tests the rule that closing parentheses, variables, and numbers must be followed only by
        ///   an operator or closing parenthesis.
        /// </summary>
        /// <param name="tokens"> a list of <see cref="Token"/> representing the <see cref="Formula"/></param>
        /// <returns> an empty string if the test passes </returns>
        /// <returns> a string with an error message if the test fails </returns>
        private static string ExtraFollowingRule(List<Token> tokens)
        {
            int secondIndex = 1;

            while (secondIndex < tokens.Count)
            {
                Token firstToken = tokens[secondIndex - 1];
                Token secondToken = tokens[secondIndex];
                secondIndex++;

                if ((firstToken.TokenType == Token.Type.Number || firstToken.TokenType == Token.Type.Variable 
                || firstToken.TokenType == Token.Type.CloseParen) && (secondToken.TokenType != Token.Type.Operate
                                                                    && secondToken.TokenType != Token.Type.CloseParen))
                {
                    return "The wrong character: " + secondToken.Contents +
                           ", following a " + firstToken.Contents + " was detected at index " + (secondIndex - 1);
                }
            }

            return string.Empty;
        }
        
        
    }
    
}

/// <summary>
///   Used to report syntax errors in the argument to the Formula constructor.
/// </summary>
public class FormulaFormatException : Exception
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaFormatException"/> class.
    ///   <para>
    ///      Constructs a FormulaFormatException containing the explanatory message.
    ///   </para>
    /// </summary>
    /// <param name="message"> A developer defined message describing why the exception occured.</param>
    public FormulaFormatException( string message )
        : base( message )
    {
        // All this does is call the base constructor. No extra code needed.
    }
}

/// <summary>
/// Used as a possible return value of the Formula.Evaluate method.
/// </summary>
public class FormulaError
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="FormulaError"/> class.
    ///   <para>
    ///     Constructs a FormulaError containing the explanatory reason.
    ///   </para>
    /// </summary>
    /// <param name="message"> Contains a message for why the error occurred.</param>
    public FormulaError( string message )
    {
        Reason = message;
    }

    /// <summary>
    ///  Gets the reason why this FormulaError was created.
    /// </summary>
    public string Reason { get; private set; }
}

/// <summary>
///   Any method meeting this type signature can be used for
///   looking up the value of a variable.
/// </summary>
/// <exception cref="ArgumentException">
///   If a variable name is provided that is not recognized by the implementing method,
///   then the method should throw an ArgumentException.
/// </exception>
/// <param name="variableName">
///   The name of the variable (e.g., "A1") to lookup.
/// </param>
/// <returns> The value of the given variable (if one exists). </returns>
public delegate double Lookup( string variableName );
