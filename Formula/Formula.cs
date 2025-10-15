// Skeleton written by Joe Zachary for CS 3500, September 2013
// Read the entire skeleton carefully and completely before you
// do anything else!

// Version 1.1 (9/22/13 11:45 a.m.)

// Change log:
//  (Version 1.1) Repaired mistake in GetTokens
//  (Version 1.1) Changed specification of second constructor to
//                clarify description of how validation works

// (Daniel Kopta) 
// Version 1.2 (9/10/17) 

// Change log:
//  (Version 1.2) Changed the definition of equality with regards
//                to numeric tokens

using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace SpreadsheetUtilities
{
    /// <summary>
    /// Author:    Clay Sandos
    /// Partner:   None
    /// Date:      January 28, 2024
    /// Course:    CS3500, University of Utah, School of Computing
    /// Copyright: CS3500 & Clay Sandos - This work may not
    ///            be copied for use in Academic Coursework.
    /// 
    /// I, Clay Sandos, certify that I wrote this code from scratch and
    /// did not copy it in part or whole from another source. All
    /// references used in the completion of the assignments are cited
    /// in my README file.
    /// 
    /// File Contents
    ///
    /// The Formula library class is capable of evaluating non-negative double-precision floating-point arithmetic expressions 
    /// written in standard infix notation for my Spreadsheet program. Supports variable value retrieval through the use of a 
    /// lookup delegate variable passed into the Evaluate method. Uses a normalize delegate variable passed into the Formula
    /// constructor to convert variables into a common form. Uses a validation delegate variable passed into the Formula 
    /// constructor to validate extra variable restrictions. No unary operators, spaces delimit tokens.
    /// 
    /// </summary>

    /// <summary>
    /// Represents formulas written in standard infix notation using standard precedence
    /// rules.  The allowed symbols are non-negative numbers written using double-precision 
    /// floating-point syntax (without unary preceeding '-' or '+'); 
    /// variables that consist of a letter or underscore followed by 
    /// zero or more letters, underscores, or digits; parentheses; and the four operator 
    /// symbols +, -, *, and /.  
    ///   
    /// Spaces are significant only insofar that they delimit tokens.  For example, "xy" is
    /// a single variable, "x y" consists of two variables "x" and y; "x23" is a single variable; 
    /// and "x 23" consists of a variable "x" and a number "23".
    /// 
    /// Associated with every formula are two delegates:  a normalizer and a validator.  The
    /// normalizer is used to convert variables into a canonical form, and the validator is used
    /// to add extra restrictions on the validity of a variable (beyond the standard requirement 
    /// that it consist of a letter or underscore followed by zero or more letters, underscores,
    /// or digits.)  Their use is described in detail in the constructor and method comments.
    /// </summary>
    public class Formula
    {
        /// <summary>
        /// Private string to hold the Formula
        /// </summary>
        private string Form { get; }


        /// <summary>
        /// Private HashSet to hold the normalized Formula variables
        /// </summary>
        private HashSet<string> Vars { get; set; }


        /// <summary>
        /// Private Func to hold the Normalize func
        /// </summary>
        private Func<string, string> Norm { get; }


        /// <summary>
        /// Creates a Formula from a string that consists of an infix expression written as
        /// described in the class comment.  If the expression is syntactically invalid,
        /// throws a FormulaFormatException with an explanatory Message.
        /// 
        /// The associated normalizer is the identity function, and the associated validator
        /// maps every string to true.  
        /// </summary>
        public Formula(String formula) :
            this(formula, s => s, s => true)
        {

        }


        /// <summary>
        /// Creates a Formula from a string that consists of an infix expression written as
        /// described in the class comment.  If the expression is syntactically incorrect,
        /// throws a FormulaFormatException with an explanatory Message.
        /// 
        /// The associated normalizer and validator are the second and third parameters,
        /// respectively.  
        /// 
        /// If the formula contains a variable v such that normalize(v) is not a legal variable, 
        /// throws a FormulaFormatException with an explanatory message. 
        /// 
        /// If the formula contains a variable v such that isValid(normalize(v)) is false,
        /// throws a FormulaFormatException with an explanatory message.
        /// 
        /// Suppose that N is a method that converts all the letters in a string to upper case, and
        /// that V is a method that returns true only if a string consists of one letter followed
        /// by one digit.  Then:
        /// 
        /// new Formula("x2+y3", N, V) should succeed
        /// new Formula("x+y3", N, V) should throw an exception, since V(N("x")) is false
        /// new Formula("2x+y3", N, V) should throw an exception, since "2x+y3" is syntactically incorrect.
        /// </summary>
        public Formula(String formula, Func<string, string> normalize, Func<string, bool> isValid)
        {
            HashSet<string> variables = new HashSet<string>();
            parsingRules(formula, normalize, isValid, ref variables);
            Form = formula;
            Norm = normalize;
            Vars = variables;
        }


        /// <summary>
        /// Evaluates this Formula, using the lookup delegate to determine the values of
        /// variables.  When a variable symbol v needs to be determined, it should be looked up
        /// via lookup(normalize(v)). (Here, normalize is the normalizer that was passed to 
        /// the constructor.)
        /// 
        /// For example, if L("x") is 2, L("X") is 4, and N is a method that converts all the letters 
        /// in a string to upper case:
        /// 
        /// new Formula("x+7", N, s => true).Evaluate(L) is 11
        /// new Formula("x+7").Evaluate(L) is 9
        /// 
        /// Given a variable symbol as its parameter, lookup returns the variable's value 
        /// (if it has one) or throws an ArgumentException (otherwise).
        /// 
        /// If no undefined variables or divisions by zero are encountered when evaluating 
        /// this Formula, the value is returned.  Otherwise, a FormulaError is returned.  
        /// The Reason property of the FormulaError should have a meaningful explanation.
        ///
        /// This method should never throw an exception.
        /// </summary>
        public object Evaluate(Func<string, double> lookup)
        {
            bool error = false;
            Stack<double> val = new();
            Stack<string> op = new();

            IEnumerable<string> tokens = GetTokens(Form.ToString());

            foreach (string token in tokens)
            {
                if (token == "(")
                {
                    op.Push(token);
                }
                else if (token == ")")
                {
                    // Checks for an addition/subtraction operator, pushes result of operation
                    checkAddSub(val, op);

                    if (op.Peek() == "(")
                    {
                        op.Pop();
                    }

                    // Checks for a multiplication/division operator, pushes result of operation
                    error = checkMultDiv(val, op);
                    if (error == true)
                    {
                        return new FormulaError("Invalid formula. Can't divide by zero.");
                    }
                }
                else if (token == "*" || token == "/")
                {
                    op.Push(token);
                }
                else if (token == "+" || token == "-")
                {
                    checkAddSub(val, op);

                    op.Push(token);
                }
                else if (double.TryParse(token, out double num))
                {
                    error = checkMultDivVal(val, op, num);
                    if (error == true)
                    {
                        return new FormulaError("Invalid formula. Can't divide by zero.");
                    }
                }
                else if (char.IsLetter(token, 0))
                {
                    double value;
                    try
                    {
                        value = lookup.Invoke(Norm.Invoke(token));
                    }
                    catch (ArgumentException)
                    {
                        return new FormulaError("Variable does not exist.");
                    }

                    error = checkMultDivVal(val, op, value);
                    if (error == true)
                    {
                        return new FormulaError("Invalid formula. Can't divide by zero.");
                    }
                }
            }
            double answer = 0;

            // Final answer
            if (op.Count == 0 && val.Count == 1)
            {
                answer = val.Pop();
            }
            else if (op.Count == 1)
            {
                checkAddSub(val, op);
                answer = val.Pop();
            }
            return answer;
        }


        /// <summary>
        /// Enumerates the normalized versions of all of the variables that occur in this 
        /// formula.  No normalization may appear more than once in the enumeration, even 
        /// if it appears more than once in this Formula.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        /// 
        /// new Formula("x+y*z", N, s => true).GetVariables() should enumerate "X", "Y", and "Z"
        /// new Formula("x+X*z", N, s => true).GetVariables() should enumerate "X" and "Z".
        /// new Formula("x+X*z").GetVariables() should enumerate "x", "X", and "z".
        /// </summary>
        public IEnumerable<String> GetVariables()
        {
            IEnumerable<string> newVars = Vars;
            return newVars;
        }


        /// <summary>
        /// Returns a string containing no spaces which, if passed to the Formula
        /// constructor, will produce a Formula f such that this.Equals(f).  All of the
        /// variables in the string should be normalized.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        /// 
        /// new Formula("x + y", N, s => true).ToString() should return "X+Y"
        /// new Formula("x + Y").ToString() should return "x+Y"
        /// </summary>
        public override string ToString()
        {
            StringBuilder newFormula = new StringBuilder();
            IEnumerable<string> tokens = GetTokens(Form);
            foreach (string token in tokens)
            {
                if (token == "(" || token == ")" || token == "+" || token == "-" || token == "*" || token == "/")
                {
                    newFormula.Append(token);
                }
                else if (double.TryParse(token, out double num))
                {
                    newFormula.Append(num);
                }
                else if (char.IsLetter(token, 0))
                {
                    Vars.TryGetValue(Norm.Invoke(token), out string? val);
                    newFormula.Append(val);
                }
            }
            return newFormula.ToString();
        }


        /// <summary>
        ///  <change> make object nullable </change>
        ///
        /// If obj is null or obj is not a Formula, returns false.  Otherwise, reports
        /// whether or not this Formula and obj are equal.
        /// 
        /// Two Formulae are considered equal if they consist of the same tokens in the
        /// same order.  To determine token equality, all tokens are compared as strings 
        /// except for numeric tokens and variable tokens.
        /// Numeric tokens are considered equal if they are equal after being "normalized" 
        /// by C#'s standard conversion from string to double, then back to string. This 
        /// eliminates any inconsistencies due to limited floating point precision.
        /// Variable tokens are considered equal if their normalized forms are equal, as 
        /// defined by the provided normalizer.
        /// 
        /// For example, if N is a method that converts all the letters in a string to upper case:
        ///  
        /// new Formula("x1+y2", N, s => true).Equals(new Formula("X1  +  Y2")) is true
        /// new Formula("x1+y2").Equals(new Formula("X1+Y2")) is false
        /// new Formula("x1+y2").Equals(new Formula("y2+x1")) is false
        /// new Formula("2.0 + x7").Equals(new Formula("2.000 + x7")) is true
        /// </summary>
        public override bool Equals(object? obj)
        {
            bool equal = false;

            if (obj != null && obj.ToString() != "")
            {
                try
                {
                    Formula formula2 = new Formula(obj.ToString());
                    if (this.ToString().Equals(obj.ToString()))
                    {
                        equal = true;
                    }
                }
                catch (FormulaFormatException)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
            return equal;
        }


        /// <summary>
        ///   <change> We are now using Non-Nullable objects.  Thus neither f1 nor f2 can be null!</change>
        /// Reports whether f1 == f2, using the notion of equality from the Equals method.
        /// 
        /// </summary>
        public static bool operator ==(Formula f1, Formula f2)
        {
            bool equal = false;

            if (f1.Equals(f2))
            {
                equal = true;
            }

            return equal;
        }


        /// <summary>
        ///   <change> We are now using Non-Nullable objects.  Thus neither f1 nor f2 can be null!</change>
        ///   <change> Note: != should almost always be not ==, if you get my meaning </change>
        ///   Reports whether f1 != f2, using the notion of equality from the Equals method.
        /// </summary>
        public static bool operator !=(Formula f1, Formula f2)
        {
            return !(f1 == f2);
        }


        /// <summary>
        /// Returns a hash code for this Formula.  If f1.Equals(f2), then it must be the
        /// case that f1.GetHashCode() == f2.GetHashCode().  Ideally, the probability that two 
        /// randomly-generated unequal Formulae have the same hash code should be extremely small.
        /// </summary>
        public override int GetHashCode()
        {
            int hashCode = 0;
            IEnumerable<string> tokens = GetTokens(Form);
            foreach (string token in tokens)
            {
                if(double.TryParse(token, out double num))
                {
                    hashCode += num.ToString().GetHashCode();
                }
                else
                {
                    hashCode += token.GetHashCode();
                }
            }
            return hashCode;
        }


        /// <summary>
        /// Given an expression, enumerates the tokens that compose it.  Tokens are left paren;
        /// right paren; one of the four operator symbols; a string consisting of a letter or underscore
        /// followed by zero or more letters, digits, or underscores; a double literal; and anything that doesn't
        /// match one of those patterns.  There are no empty tokens, and no token contains white space.
        /// </summary>
        private static IEnumerable<string> GetTokens(String formula)
        {
            // Patterns for individual tokens
            String lpPattern = @"\(";
            String rpPattern = @"\)";
            String opPattern = @"[\+\-*/]";
            String varPattern = @"[a-zA-Z_](?: [a-zA-Z_]|\d)*";
            String doublePattern = @"(?: \d+\.\d* | \d*\.\d+ | \d+ ) (?: [eE][\+-]?\d+)?";
            String spacePattern = @"\s+";

            // Overall pattern
            String pattern = String.Format("({0}) | ({1}) | ({2}) | ({3}) | ({4}) | ({5})",
                                          lpPattern, rpPattern, opPattern, varPattern, doublePattern, spacePattern);

            // Enumerate matching tokens that don't consist solely of white space.
            foreach (String s in Regex.Split(formula, pattern, RegexOptions.IgnorePatternWhitespace))
            {
                if (!Regex.IsMatch(s, @"^\s*$", RegexOptions.Singleline))
                {
                    yield return s;
                }
            }
        }


        /// <summary>
        /// Private helper method to check the parsing rules of a formula. Validates, normalizes, and tracks variables.
        /// Creates an invariant in the constructor -> formula always valid
        /// </summary>
        /// <param name="formula"> formula to check </param>
        /// <param name="normalize"> func to normalize variables </param>
        /// <param name="iValid"> func to validate variables </param>
        /// <returns></returns>
        private bool parsingRules(string formula, Func<string, string> normalize, Func<string, bool> isValid, ref HashSet<string> variables)
        {
            int openParen = 0;
            int closeParen = 0;
            int index = 0;
            string prevToken = "";

            // One token rule
            if (formula == null || formula == "" || formula == " ")
            {
                throw new FormulaFormatException("Invalid syntax: Formula must have at least one token.");
            }

            IEnumerable<string> tokens = GetTokens(formula);

            foreach (string token in tokens)
            {
                if (index == 0)
                {
                    // Starting token rule
                    if (token == "(")
                    {
                        openParen++;
                    }
                    else if (double.TryParse(token, out double num))
                    {
                        // Valid
                    }
                    else if (char.IsLetter(token, 0))
                    {
                        checkVariable(token, normalize, isValid, variables);
                    }
                    else
                    {
                        throw new FormulaFormatException("Invalid syntax. First token must be an opening parenthesis, number, or variable.");
                    }
                }
                else if (index < tokens.Count() - 1)
                {
                    // Continues if currentToken is an opening parenthesis
                    if (parenthesisOperatorFollowingRule(tokens, token, ref prevToken, variables, ref openParen, ref index, normalize, isValid))
                    {
                        continue;
                    }

                    // Continues if currentToken is a closing parenthesis
                    if (extraFollowingRule(tokens, token, ref prevToken, ref closeParen, ref openParen, ref index))
                    {
                        continue;
                    }
                }
                // Ending token rule
                else if (index == tokens.Count() - 1)
                {
                    parenthesisOperatorFollowingRule(tokens, token, ref prevToken, variables, ref openParen, ref index, normalize, isValid);

                    // Continues if currentToken is a closing parenthesis
                    if (extraFollowingRule(tokens, token, ref prevToken, ref closeParen, ref openParen, ref index))
                    {
                        continue;
                    }
                }
                index++;
                prevToken = token;
            }

            // Balanced parenthesis rule
            if (closeParen != openParen)
            {
                throw new FormulaFormatException("Invalid syntax. Formula must have an equal number of opening and closing parenthesis.");
            }
            return true;
        }


        /// <summary>
        /// Private helper method to check that the token following a closing parenthesis, number, or variable is a 
        /// closing parenthesis or operator. Last token can't be an operator.
        /// </summary>
        /// <param name="tokens"> IEnumerable of tokens in the formula </param>
        /// <param name="currentToken"> token to check </param>
        /// <param name="prevToken"> previous token </param>
        /// <param name="closeParen"> number of closing parenthesis </param>
        /// <param name="openParen"> number of opening parenthesis </param>
        /// <param name="index"> current index in the formula </param>
        /// <returns></returns>
        /// <exception cref="FormulaFormatException"></exception>
        private bool extraFollowingRule(IEnumerable<string> tokens, string currentToken, ref string prevToken, ref int closeParen, ref int openParen, ref int index)
        {
            if (index < tokens.Count() - 1)
            {
                // Middle extra following rule
                if (prevToken == ")" || double.TryParse(prevToken, out double num) || char.IsLetter(prevToken, 0))
                {
                    if (currentToken == ")")
                    {
                        closeParen++;

                        // Right parenthesis rule
                        if (closeParen > openParen)
                        {
                            throw new FormulaFormatException("Invalid syntax. Formula has more closing than opening parenthesis.");
                        }

                        index++;
                        prevToken = currentToken;
                        return true;
                    }
                    else if (currentToken == "+" || currentToken == "-" || currentToken == "*" || currentToken == "/")
                    {
                        // Valid
                    }
                    else
                    {
                        throw new FormulaFormatException("Invalid syntax. Middle token following a closing parenthesis, number, or variable must be a " +
                            "closing parenthesis or operator.");
                    }
                }
            }
            else if (index == tokens.Count() - 1)
            {
                // Last extra following rule
                if (prevToken == ")" || double.TryParse(prevToken, out double num) || char.IsLetter(prevToken, 0))
                {
                    if (currentToken == ")")
                    {
                        closeParen++;

                        // Right parenthesis rule
                        if (closeParen > openParen)
                        {
                            throw new FormulaFormatException("Invalid syntax. Formula has more closing than opening parenthesis.");
                        }

                        index++;
                        prevToken = currentToken;
                        return true;
                    }
                    else
                    {
                        throw new FormulaFormatException("Invalid syntax. Last token following a closing parenthesis, number, or variable must be a " +
                            "closing parenthesis.");
                    }
                }
            }
            return false;
        }


        /// <summary>
        /// Private helper method to check that the token following an opening parenthesis or operator is an 
        /// opening parenthesis, number, or variable. Last token can't be an opening parenthesis.
        /// </summary>
        /// <param name="tokens"> IEnumerable of tokens in the formula </param>
        /// <param name="currentToken"> token to check </param>
        /// <param name="prevToken"> previous token </param>
        /// <param name="variables"> HashSet containing normalized + validated variables of the formula </param>
        /// <param name="openParen"> number of opening parenthesis </param>
        /// <param name="index"> current index in the formula </param>
        /// <param name="normalize"> func to normalize variables </param>
        /// <param name="isValid"> func to validate variables </param>
        /// <returns></returns>
        /// <exception cref="FormulaFormatException"></exception>
        private bool parenthesisOperatorFollowingRule(IEnumerable<string> tokens, string currentToken, ref string prevToken, HashSet<string> variables,
            ref int openParen, ref int index, Func<string, string> normalize, Func<string, bool> isValid)
        {
            if (index < tokens.Count() - 1)
            {
                // Middle parenthesis/operator following rule
                if (prevToken == "(" || prevToken == "+" || prevToken == "-" || prevToken == "*" || prevToken == "/")
                {
                    if (currentToken == "(")
                    {
                        openParen++;
                        index++;
                        prevToken = currentToken;
                        return true;
                    }
                    else if (double.TryParse(currentToken, out double num))
                    {
                        // Valid
                    }
                    else if (char.IsLetter(currentToken, 0))
                    {
                        checkVariable(currentToken, normalize, isValid, variables);
                    }
                    else
                    {
                        throw new FormulaFormatException("Invalid syntax. Middle token following an opening parenthesis or operator must be an " +
                            "opening parenthesis, number, or variable.");
                    }
                }
            }

            if (index == tokens.Count() - 1)
            {
                // Last operator following rule
                if (prevToken == "+" || prevToken == "-" || prevToken == "*" || prevToken == "/")
                {
                    if (double.TryParse(currentToken, out double num))
                    {
                        // Valid
                    }
                    else if (char.IsLetter(currentToken, 0) || currentToken.StartsWith("_"))
                    {
                        checkVariable(currentToken, normalize, isValid, variables);
                    }
                    else
                    {
                        throw new FormulaFormatException("Invalid syntax. Last token following an operator must be a " +
                            "number or variable.");
                    }
                }
            }
            return false;
        }


        /// <summary>
        /// Private helper method to check variables. Validates, normalizes, and adds each variable in the formula
        /// to the variables set. No duplicates variables are added.
        /// </summary>
        /// <param name="currentToken"> variable to check </param>
        /// <param name="normalize"> func to normalize variables </param>
        /// <param name="isValid"> func to validate variables </param>
        /// <param name="variables"> HashSet containing normalized + validated variables of the formula </param>
        /// <exception cref="FormulaFormatException"></exception>
        private void checkVariable(string currentToken, Func<string, string> normalize, Func<string, bool> isValid, HashSet<string> variables)
        {
            string normalizedToken = normalize.Invoke(currentToken);
            if (isValid.Invoke(normalizedToken))
            {
                if (!Regex.IsMatch(normalizedToken, @"^\s*$", RegexOptions.Singleline))
                {
                    variables.Add(normalizedToken);
                }
            }
            else
            {
                throw new FormulaFormatException("Invalid variable. Doesn't meet criteria.");
            }
        }


        /// <summary>
        /// Private helper method to check whether an addition/subtraction operator is already on 
        /// the stack, pushes the result of the operation if it can be performed.
        /// </summary>
        /// <param name="val"> Stack of value tokens </param>
        /// <param name="op"> Stack of operator tokens </param>
        /// <exception cref="ArgumentException"> Insufficient number of values to perform operation </exception>
        private static void checkAddSub(Stack<double> val, Stack<string> op)
        {
            if (op.checkTopAS())
            {
                double second = val.Pop();
                double first = val.Pop();
                string function = op.Pop();

                if (function == "+")
                {
                    val.Push(first + second);
                }
                else if (function == "-")
                {
                    val.Push(first - second);
                }
            }
        }


        /// <summary>
        /// Private helper method to check whether a multiplication/division operator is already on 
        /// the stack, pushes the result of the operation if it can be performed. Returns true
        /// if division by zero occurs, false otherwise.
        /// </summary>
        /// <param name="val"> Stack of value tokens </param>
        /// <param name="op"> Stack of operator tokens </param>
        /// <exception cref="ArgumentException"> Insufficient number of values to perform operation, Can't divide by zero </exception>
        private static bool checkMultDiv(Stack<double> val, Stack<string> op)
        {
            if (op.checkTopMD())
            {
                double second = val.Pop();
                double first = val.Pop();
                string function = op.Pop();

                if (function == "*")
                {
                    val.Push(first * second);
                }
                else if (function == "/")
                {
                    if (second == 0)
                    {
                        return true;
                    }

                    val.Push(first / second);
                }
            }
            return false;
        }


        /// <summary>
        /// Private helper method to check whether a multiplication/division operator is already on 
        /// the stack, pushes the result of the operation if it can be performed. Returns true
        /// if division by zero occurs, false otherwise.
        /// </summary>
        /// <param name="val"> Stack of value tokens </param>
        /// <param name="op"> Stack of operator tokens </param>
        /// <param name="value"> Value to perform the operation with </param>
        /// <exception cref="ArgumentException"> Value stack empty, Can't divide by zero </exception>
        private static bool checkMultDivVal(Stack<double> val, Stack<string> op, double value)
        {
            if (op.checkTopMD())
            {
                double first = val.Pop();
                string function = op.Pop();

                if (function == "*")
                {
                    val.Push(first * value);

                }
                else if (function == "/")
                {
                    if (value == 0)
                    {
                        return true;
                    }

                    val.Push(first / value);
                }
            }
            else
            {
                // If no (multiplication/division) operators on stack, push value
                val.Push(value);
            }
            return false;
        }
    }


    /// <summary>
    /// Used to report syntactic errors in the argument to the Formula constructor.
    /// </summary>
    public class FormulaFormatException : Exception
    {
        /// <summary>
        /// Constructs a FormulaFormatException containing the explanatory message.
        /// </summary>
        public FormulaFormatException(String message)
            : base(message)
        {
        }
    }


    /// <summary>
    /// Used as a possible return value of the Formula.Evaluate method.
    /// </summary>
    public struct FormulaError
    {
        /// <summary>
        /// Constructs a FormulaError containing the explanatory reason.
        /// </summary>
        /// <param name="reason"></param>
        public FormulaError(String reason)
            : this()
        {
            Reason = reason;
        }

        /// <summary>
        ///  The reason why this FormulaError was created.
        /// </summary>
        public string Reason { get; private set; }
    }


    /// <summary>
    /// Author:    Clay Sandos
    /// Partner:   None
    /// Date:      January 12, 2024
    /// Course:    CS3500, University of Utah, School of Computing
    /// Copyright: CS3500 & Clay Sandos - This work may not
    ///            be copied for use in Academic Coursework.
    /// 
    /// I, Clay Sandos, certify that I wrote this code from scratch and
    /// did not copy it in part or whole from another source. All
    /// references used in the completion of the assignments are cited
    /// in my README file.
    /// 
    /// File Contents
    ///
    /// This extension class contains methods to check if the operator stack contains an
    /// operator and if it's addition, subtraction, multiplication, or division.
    /// 
    /// </summary>
    public static class onTop
    {
        /// <summary>
        /// Extension method to check whether there is an operator and if it's addition or subtraction
        /// </summary>
        /// <param name="opStack"> Stack of operator tokens </param>
        /// <returns> true if there's an addition or subtraction operator on top </returns>
        public static bool checkTopAS(this Stack<string> opStack)
        {
            if (opStack.Count != 0 && (opStack.Peek() == "+" || opStack.Peek() == "-"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// Extension method to check whether there is an operator and if it's multiplication or division
        /// </summary>
        /// <param name="opStack"> Stack of operator tokens </param>
        /// <returns> true if there's a multiplication or division operator on top </returns>
        public static bool checkTopMD(this Stack<string> opStack)
        {
            if (opStack.Count != 0 && (opStack.Peek() == "*" || opStack.Peek() == "/"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

// <change>
//   If you are using Extension methods to deal with common stack operations (e.g., checking for
//   an empty stack before peeking) you will find that the Non-Nullable checking is "biting" you.
//
//   To fix this, you have to use a little special syntax like the following:
//
//       public static bool OnTop<T>(this Stack<T> stack, T element1, T element2) where T : notnull
//
//   Notice that the "where T : notnull" tells the compiler that the Stack can contain any object
//   as long as it doesn't allow nulls!
// </change>
