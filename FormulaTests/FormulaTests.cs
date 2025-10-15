using Microsoft.VisualStudio.TestTools.UnitTesting;
using SpreadsheetUtilities;
using System.Collections;

namespace FormulaTests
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
    /// This FormulaTests MSTest project tests methods of Formula for use in my Spreadsheet program.
    /// 
    /// </summary>
    [TestClass]
    public class FormulaTests
    {
        // Tests that a FormulaFormatException is thrown when the Formula is null
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void nullFormula2()
        {
            Formula formula = new Formula(null);
        }

        // Tests that a FormulaFormatException is thrown when the Formula is whitespace
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void spaceFormula()
        {
            Formula formula = new Formula(" ");
        }

        // Tests that a FormulaFormatException is thrown when a formula contains
        // anything other than (, ), +, -, *, /, variables, and decimal real numbers
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void specificTokenRule()
        {
            Formula formula = new Formula("3$2");
        }

        // Tests that a FormulaFormatException is thrown when a variable contains special characters
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void specialVar()
        {
            Formula formula = new Formula("A$2");
        }

        // Tests that a FormulaFormatException is thrown when a formula doesn't
        // contain at least one token
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void oneTokenRule()
        {
            Formula formual = new Formula("");
        }

        // Tests that a FormulaFormatException is thrown when the number of closing
        // parenthesis is greater than the number of opening parenthesis in the middle
        // of the formula
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void rightParenthesisRuleMiddle()
        {
            Formula formula = new Formula("(3+2)))-1");
        }

        // Tests that a FormulaFormatException is thrown when the number of closing
        // parenthesis is greater than the number of opening parenthesis at the end
        // of the formula
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void rightParenthesisRuleEnd()
        {
            Formula formula = new Formula("(3+2))");
        }

        // Tests that a FormulaFormatException is thrown when the total number of
        // opening parenthesis is not equal to the total number of closing parenthesis
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void balancedParenthesisRule()
        {
            Formula formula = new Formula("((3+2)-1");
        }

        // Tests that a FormulaFormatException is thrown when the first token is an operator
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void startingTokenRule()
        {
            Formula formula = new Formula("*(3+2)");
        }

        // Tests that a FormulaFormatException is thrown when the first token is an operator followed by another operator
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void startingTokenRule2()
        {
            Formula formula = new Formula("**(3+2)");
        }

        // Tests that a FormulaFormatException is thrown when the first token is a special character
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void specialStartingTokenRule()
        {
            Formula formula = new Formula("$(3+2)");
        }

        // Tests that a FormulaFormatException is thrown when the last token is an addition operator
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void endingRuleAddition()
        {
            Formula formula = new Formula("(3+2)+");
        }

        // Tests that a FormulaFormatException is thrown when the last token is an operator following another operator
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void doubleEndingRuleOperations()
        {
            Formula formula = new Formula("(3+2)++");
        }

        // Tests that a FormulaFormatException is thrown when the last token is a special character
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void specialEndingTokenRule()
        {
            Formula formula = new Formula("(3+2)$");
        }

        // Tests that a FormulaFormatException is thrown when the token following an
        // opening parenthesis is a special character
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void parenthesisOperatorFollowingRule()
        {
            Formula formula = new Formula("(*)");
        }

        // Tests that a FormulaFormatException is thrown when the token following an
        // operator is a special character
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void specialOperatorFollowingRule()
        {
            Formula formula = new Formula("2+$");
        }

        // Tests that a FormulaFormatException is thrown when a token following an
        // operator is a special character in the middle of the formula
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void middleSpecialOperatorFollowingRule()
        {
            Formula formula = new Formula("(2+$)+(#+1)");
        }

        // Tests that a FormulaFormatException is thrown when attempting to multiply parenthesis by a number
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraFollowingRule()
        {
            Formula formula = new Formula("(3+3)3");
        }

        // Tests that a FormulaFormatException is thrown when attempting to multiply parenthesis by a variable
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraFollowingRuleVar()
        {
            Formula formula = new Formula("(3+3)A1");
        }

        // Tests that a FormulaFormatException is thrown when the token following a number is a number
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraFollowingRule2()
        {
            Formula formula = new Formula("3 3");
        }

        // Tests that a FormulaFormatException is thrown when the token following a number is a variable
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraFollowingRuleVar1()
        {
            Formula formula = new Formula("3 A1");
        }

        // Tests that a FormulaFormatException is thrown when the token following a variable is a number
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void revExtraFollowingRuleVar2()
        {
            Formula formula = new Formula("A1 3");
        }

        // Tests that a FormulaFormatException is thrown when the token following a variable is a variable
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraFollowingRuleVar3()
        {
            Formula formula = new Formula("A1 A1");
        }

        // Tests that a FormulaFormatException is thrown when attempting to multiply a number by parenthesis
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraLeadingRule()
        {
            Formula formula = new Formula("3(3+3)");
        }

        // Tests that a FormulaFormatException is thrown when attempting to multiply a variable by parenthesis
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void extraLeadingRuleVar()
        {
            Formula formula = new Formula("A1(3+3)");
            double num = 30.0;
            Assert.AreEqual(formula.Evaluate(lookupFunc), num);
        }

        // Tests that a FormulaFormatException is thrown when a variable contains a space
        // (invalid variable)
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void spaceVariable2()
        {
            Formula formula = new Formula("A 4+2");
        }

        // Tests that a FormulaFormatException is thrown when a variable contains a special character
        // (invalid variable)
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void specialCharVariable()
        {
            Formula formula = new Formula("A#5+2");
        }

        // Tests that a FormulaFormatException is thrown when a variable contains numbers followed by letters
        // (invalid variable)
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void numLetterVar()
        {
            Formula formula = new Formula("1A+2E");
        }

        // Tests that a FormulaFormatException is thrown when a variable in the middle of the formula
        // contains numbers followed by letters (invalid variable)
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void middleNumLetterVar()
        {
            Formula formula = new Formula("(1A+2E)+(4T+2D)");
        }

        // Tests that a FormulaFormatException is thrown when a variable at the end of the formula
        // contains numbers followed by letters (invalid variable)
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void lastNumLetterVar()
        {
            Formula formula = new Formula("(1A+2E)/2D");
        }

        // Tests that a FormulaFormatException is thrown for variables that don't meet the validate Func criteria
        [TestMethod, ExpectedException(typeof(FormulaFormatException))]
        public void isNotValid()
        {
            Formula formula1 = new Formula("A1+A1", s => s, s => false);
        }

        // Tests that basic addition is valid
        [TestMethod]
        public void basicAddition()
        {
            Formula formula = new Formula("2+2");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            string number = "4";
            double.TryParse(number, out double num2);
            Assert.IsTrue(num.ToString() == num2.ToString());
        }

        // Tests that basic subtraction is valid
        [TestMethod]
        public void basicSubtraction()
        {
            Formula formula = new Formula("2-2");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 0.0);
        }

        // Tests that basic multiplication is valid
        [TestMethod]
        public void basicMultiplication()
        {
            Formula formula = new Formula("2*2");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 4.0);
        }

        // Tests that basic division is valid
        [TestMethod]
        public void basicDivision()
        {
            Formula formula = new Formula("2/2");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 1.0);
        }

        // Tests that basic addition with variables is valid
        [TestMethod]
        public void basicAdditionVar()
        {
            Formula formula = new Formula("A1+A1");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 4.0);
        }

        // Tests that basic subtraction with variables is valid
        [TestMethod]
        public void basicSubtractionVar()
        {
            Formula formula = new Formula("A1-A1");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 0.0);
        }

        // Tests that basic multiplication with variables is valid
        [TestMethod]
        public void basicMultiplicationVar()
        {
            Formula formula = new Formula("A1*A1");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 4.0);
        }

        // Tests that basic division with variables is valid
        [TestMethod]
        public void basicDivisionVar()
        {
            Formula formula = new Formula("A1/A1");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 1.0);
        }

        // Tests that basic addition with parenthesis are valid
        [TestMethod]
        public void parenAddition()
        {
            Formula formula = new Formula("(2+2)");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 4.0);
        }

        // Tests that basic subtraction with parenthesis are valid
        [TestMethod]
        public void parenSubtraction()
        {
            Formula formula = new Formula("(2-2)");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 0.0);
        }

        // Tests that basic multiplication with parenthesis are valid
        [TestMethod]
        public void parenMultiplication()
        {
            Formula formula = new Formula("(2*2)");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 4.0);
        }

        // Tests that basic division with parenthesis are valid
        [TestMethod]
        public void parenDivision()
        {
            Formula formula = new Formula("(2/2)");
            double.TryParse(formula.Evaluate(s => 2.0).ToString(), out double num);
            Assert.IsTrue(num == 1.0);
        }

        // Tests that basic addition with variables and parenthesis are valid
        [TestMethod]
        public void parenAdditionVar()
        {
            Formula formula = new Formula("(A1+A1)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 10.0);
        }

        // Tests that basic subtraction with variables and parenthesis are valid
        [TestMethod]
        public void parenSubtractionVar()
        {
            Formula formula = new Formula("(A1-A1)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 0.0);
        }

        // Tests that basic multiplication with variables and parenthesis are valid
        [TestMethod]
        public void parenMultiplicationVar()
        {
            Formula formula = new Formula("(A1*A1)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 25.0);
        }

        // Tests that basic division with variables and parenthesis are valid
        [TestMethod]
        public void parenDivisionVar()
        {
            Formula formula = new Formula("(A1/A1)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 1.0);
        }

        // Tests that advanced addition is valid
        [TestMethod]
        public void advancedAddition()
        {
            Formula formula = new Formula("(2+2)+2");
            double.TryParse(formula.Evaluate(null).ToString(), out double num);
            Assert.IsTrue(num == 6.0);
        }

        // Tests that advanced subtraction is valid
        [TestMethod]
        public void advancedSubtraction()
        {
            Formula formula = new Formula("(4-2)+2");
            double.TryParse(formula.Evaluate(null).ToString(), out double num);
            Assert.IsTrue(num == 4.0);
        }

        // Tests that advanced multiplcation is valid
        [TestMethod]
        public void advancedMultiplication()
        {
            Formula formula = new Formula("(2*2)*2");
            double.TryParse(formula.Evaluate(null).ToString(), out double num);
            Assert.IsTrue(num == 8.0);
        }

        // Tests that advanced division is valid
        [TestMethod]
        public void advancedDivision()
        {
            Formula formula = new Formula("(4/2)/2");
            double.TryParse(formula.Evaluate(null).ToString(), out double num);
            Assert.IsTrue(num == 1.0);
        }

        // Tests that advanced addition with variables are valid
        [TestMethod]
        public void advancedAdditionVar()
        {
            Formula formula = new Formula("(A1+A1)+A1");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 15.0);
        }

        // Tests that advanced subtraction with variables are valid
        [TestMethod]
        public void advancedSubtractionVar()
        {
            Formula formula = new Formula("(A2-A1)+A1");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 10.0);
        }

        // Tests that advanced multiplication with variables are valid
        [TestMethod]
        public void advancedMultiplicationVar()
        {
            Formula formula = new Formula("(A1*A1)*A1");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 125.0);
        }

        // Tests that advanced division with variables are valid
        [TestMethod]
        public void advancedDivisionVar()
        {
            Formula formula = new Formula("A2/(A1/A1)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 10.0);
        }

        // Tests that advanced operations are valid reversed
        [TestMethod]
        public void revAdvancedOperations()
        {
            Formula formula = new Formula("2+(2+2)");
            double.TryParse(formula.Evaluate(null).ToString(), out double num);
            Assert.IsTrue(num == 6.0);
        }

        // Tests that advanced operations with variables are valid reversed
        [TestMethod]
        public void revAdvancedOperationsVar()
        {
            Formula formula = new Formula("A1+(A1+A1)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 15.0);
        }

        // Tests that variables in the middle of the formula are valid
        [TestMethod]
        public void middleVariable()
        {
            Formula formula = new Formula("(2+A2)+(A1+2)");
            double.TryParse(formula.Evaluate(lookupFunc).ToString(), out double num);
            Assert.IsTrue(num == 19.0);
        }

        // Tests that nested parenthesis/operations are valid
        [TestMethod]
        public void nestedOperations()
        {
            Formula formula = new Formula("(2*(2+(3*2)))");
            double num = 16.0;
            Assert.AreEqual(formula.Evaluate(null), num);
        }

        // Tests that nested parenthesis/operations are valid
        [TestMethod]
        public void nestedOperations2()
        {
            Formula formula = new Formula("((2*2)/(1*2))");
            double num = 2.0;
            Assert.AreEqual(formula.Evaluate(null), num);
        }

        // Tests that nested parenthesis/operations are valid reversed
        [TestMethod]
        public void nestedOperationsRev()
        {
            Formula formula = new Formula("(((2*2)+2)*2)");
            double num = 12.0;
            Assert.AreEqual(formula.Evaluate(null), num);
        }

        // Tests that nested parenthesis/operations with variables are valid
        [TestMethod]
        public void nestedOperationsVar()
        {
            Formula formula = new Formula("((A1*A1)+A2)-A1");
            double num = 30.0;
            Assert.AreEqual(formula.Evaluate(lookupFunc), num);
        }

        // Tests that nested parenthesis/operations with variables are valid reversed
        [TestMethod]
        public void nestedOperationsVarRev()
        {
            Formula formula = new Formula("(F5*(A2+(A1*A1)))");
            double num = 0.0;
            Assert.AreEqual(formula.Evaluate(lookupFunc), num);
        }

        // Tests that the variables returned by GetVariables are normalized
        [TestMethod]
        public void getVariablesNorm()
        {
            Formula formula = new Formula("(a1+2)+(e1*tt2)", s=>s.ToUpper(),s=>true);
            IEnumerable<string> variables = formula.GetVariables();
            Assert.IsTrue(variables.Contains("A1"));
            Assert.IsTrue(variables.Contains("E1"));
            Assert.IsTrue(variables.Contains("TT2"));
        }

        // Tests that the non nullable "Equals" method functions correctly
        [TestMethod]
        public void nonNullableEqualTest()
        {
            Formula formula1 = new Formula("2*2");
            Formula formula2 = new Formula("2*2");
            Assert.IsTrue(formula1.Equals(formula2));

        }

        // Tests that the nullable "==" method functions correctly
        [TestMethod]
        public void nullableEqualTest()
        {
            Formula formula1 = new Formula("2*2");
            Formula formula2 = new Formula("2*2");
            Assert.IsTrue(formula1 == (formula2));

        }

        // Tests that the nullable "!=" method functions correctly
        [TestMethod]
        public void nullableNotEqualTest()
        {
            Formula formula1 = new Formula("2*2");
            Formula formula2 = new Formula("1*2");
            Assert.IsTrue(formula1 != formula2);

        }

        // Tests that the formula returned by "ToString" contains no spaces and normalized variables
        [TestMethod]
        public void getFormulaToString()
        {
            Formula formula1 = new Formula("( a1 + e1 )");
            Formula formula2 = new Formula("(a1+e1)");
            Assert.IsTrue(formula1.ToString() == formula2.ToString());
        }

        // Tests that two functions aren't equal using "GetHashCode"
        [TestMethod]
        public void hashCodeNotEqual()
        {
            Formula formula1 = new Formula("(5+10)-5");
            Formula formula2 = new Formula("(50+10)-8");
            Assert.IsTrue(formula1.GetHashCode() != formula2.GetHashCode());
        }

        // Tests that a formula can't be non nullable "Equals" to a null formula
        [TestMethod]
        public void nonNullableEqualsNull()
        {
            Formula formula1 = new Formula("2+2");
            Assert.IsFalse(formula1.Equals(null));
        }

        // Tests that a formula can't be non nullable "Equals" to a null formula
        [TestMethod]
        public void nonNullableEqualsnull2()
        {
            Formula formula1 = new Formula("2+2");
            Assert.IsFalse(formula1.Equals(""));
        }

        // Tests that a formula can't be non nullable "Equals" to an empty formula
        [TestMethod]
        public void nonNullableEqualsEmpty()
        {
            Formula formula1 = new Formula("2+2");
            Assert.IsFalse(formula1.Equals(" "));
        }

        // Tests that the Evaluate method returns a FormulaError when a variable doesn't exist
        [TestMethod]
        public void lookupNull()
        {
            Formula formula1 = new Formula("D2+D2");
            FormulaError error1 = (FormulaError)formula1.Evaluate(lookupFunc);
            FormulaError error2 = new FormulaError("Variable does not exist.");

            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that the lookup Func returns formula values correctly
        [TestMethod]
        public void lookup()
        {
            Formula formula1 = new Formula("A1+A1", s=>s, s => true);
            double num = 10;
            Assert.IsTrue(formula1.Evaluate(lookupFunc).Equals(num));
        }

        // Tests that the lookup Func returns formula values correctly when normalized
        [TestMethod]
        public void normalizedLookup()
        {
            Formula formula1 = new Formula("a2+a2", s => s.ToUpper(), s => true);
            double num = 20;
            Assert.IsTrue(formula1.Evaluate(lookupFunc).Equals(num));
        }

        // Tests that a FormulaError is returned when dividing by zero
        [TestMethod]
        public void divideByZeroError()
        {
            Formula formula1 = new Formula("2/0");
            FormulaError error1 = (FormulaError)formula1.Evaluate(null);
            FormulaError error2 = new FormulaError("Invalid formula. Can't divide by zero.");
            
            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that a FormulaError is returned when dividing by zero with parenthesis
        [TestMethod]
        public void divideByZeroErrorParen()
        {
            Formula formula1 = new Formula("(2/0)");
            FormulaError error1 = (FormulaError)formula1.Evaluate(null);
            FormulaError error2 = new FormulaError("Invalid formula. Can't divide by zero.");

            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that a FormulaError is returned when dividing by zero with advanced parenthesis
        [TestMethod]
        public void divideByZeroErrorAdvanced()
        {
            Formula formula1 = new Formula("(2+2)/(4-4)");
            FormulaError error1 = (FormulaError)formula1.Evaluate(null);
            FormulaError error2 = new FormulaError("Invalid formula. Can't divide by zero.");

            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that a FormulaError is returned when dividing by zero with variables
        [TestMethod]
        public void divideByZeroErrorVar()
        {
            Formula formula1 = new Formula("2/F5");
            FormulaError error1 = (FormulaError)formula1.Evaluate(lookupFunc);
            FormulaError error2 = new FormulaError("Invalid formula. Can't divide by zero.");

            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that a FormulaError is returned when dividing by zero with variables and parenthesis
        [TestMethod]
        public void divideByZeroErrorVarParen()
        {
            Formula formula1 = new Formula("(2/F5)");
            FormulaError error1 = (FormulaError)formula1.Evaluate(lookupFunc);
            FormulaError error2 = new FormulaError("Invalid formula. Can't divide by zero.");

            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that a FormulaError is returned when dividing by zero with advanced parenthesis and variables
        [TestMethod]
        public void divideByZeroErrorVarAdvanced()
        {
            Formula formula1 = new Formula("(2+A1)/(A2-A2)");
            FormulaError error1 = (FormulaError)formula1.Evaluate(lookupFunc);
            FormulaError error2 = new FormulaError("Invalid formula. Can't divide by zero.");

            Assert.AreEqual(error1.Reason, error2.Reason);
        }

        // Tests that scientific notation can be evaluated
        [TestMethod]
        public void scientificNotation()
        {
            Formula formula1 = new Formula("2e+2+2");
            double num = 202.0;
            Assert.AreEqual(formula1.Evaluate(null), num);
        }

        // Tests that two formulas with different lengths can't be nullable "=="
        [TestMethod]
        public void differentLengthsNullableNotEqual()
        {
            Formula formula1 = new Formula("2+2");
            Formula formula2 = new Formula("(2+2)*2");
            Assert.IsFalse(formula1 == formula2);
        }

        // Tests that two formulas with different lengths can't be non nullable "Equals"
        [TestMethod]
        public void differentLengthsNonNullableNotEqual()
        {
            Formula formula1 = new Formula("2+2");
            Formula formula2 = new Formula("(2+2)*2");
            Assert.IsFalse(formula1.Equals(formula2));
        }

        // Tests that two formulas with variables are nullable "=="
        [TestMethod]
        public void variablesNullableEqual()
        {
            Formula formula1 = new Formula("(A1+A1)");
            Formula formula2 = new Formula("(A1+A1)");
            Assert.IsTrue(formula1 == formula2);
        }

        // Tests that two formulas with normalized variables are nullable "=="
        [TestMethod]
        public void variablesNullableNormalizedEqual()
        {
            Formula formula1 = new Formula("(a1+a1)", s=>s.ToUpper(), s=>true);
            Formula formula2 = new Formula("(A1+A1)", s=>s.ToUpper(), s=>true);
            Assert.IsTrue(formula1 == formula2);
        }

        // Tests that two formulas with normalized variables are non nullable "Equals"
        [TestMethod]
        public void variablesNonNullableNormalizedEqual()
        {
            Formula formula1 = new Formula("(a1+a1)", s => s.ToUpper(), s => true);
            Formula formula2 = new Formula("(A1+A1)", s => s.ToUpper(), s => true);
            Assert.IsTrue(formula1.Equals(formula2));
        }

        // Tests that two formulas with different lengths aren't nullable "=="
        [TestMethod]
        public void variablesNullableNotEqual()
        {
            Formula formula1 = new Formula("A1+A1");
            Formula formula2 = new Formula("(A1+A1)*A2");
            Assert.IsFalse(formula1 == formula2);
        }

        // Tests that an invalid formula can't be non nullable "Equals"
        [TestMethod]
        public void invalidFormulaNonNullableEqual()
        {
            Formula formula1 = new Formula("2+2");
            Assert.IsFalse(formula1.Equals("$+2"));
        }

        // Tests that no normalization appears more than once in the variables enumeration
        [TestMethod]
        public void noDuplicatesVariableEnumeration()
        {
            Formula formula1 = new Formula("(A1+A2)+A1");
            List<string> varsAfter = new List<string>();
            IEnumerable<string> variables = formula1.GetVariables();
            foreach(string variable in variables)
            {
                varsAfter.Add(variable);
            }
            Console.WriteLine(varsAfter.Count());
            Assert.IsTrue(varsAfter.Count() == 2);
        }

        /// <summary>
        /// Method to test getting the value of a variable (Func)
        /// </summary>
        /// <param name="variable"> variable to get the value of </param>
        /// <returns> a double representing the variable value </returns>
        /// <exception cref="ArgumentException"></exception>
        public static double lookupFunc(string variable)
        {
            Dictionary<string, double> variables = new Dictionary<string, double>();
            variables.Add("A1", 5);
            variables.Add("A2", 10);
            variables.Add("E1", 20);
            variables.Add("E2", 40);
            variables.Add("F5", 0);
            if (variables.ContainsKey(variable))
            {
                return variables[variable];
            }
            else
            {
                throw new ArgumentException("Variable doesn't exist.");
            }
        }
    }
}