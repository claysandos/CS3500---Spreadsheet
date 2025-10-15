using FormulaEvaluator;

namespace FormulaEvaluatorTester
{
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
    /// This console application tests methods of FormulaEvaluator for use in my Spreadsheet program.
    /// 
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {

            // Tests all exceptions in the FormulaEvaluator
            errors();
            Console.WriteLine("");


            // Tests whitespace expressions with no parenthesis in the FormulaEvaluator
            whitespaceNoParenthesis();
            Console.WriteLine("");


            // Tests whitespace expressions with parenthesis in the FormulaEvaluator
            whitespaceParenthesis();
            Console.WriteLine("");


            // Tests basic expressions in the FormulaEvaluator
            basics();
            Console.WriteLine("");


            // Tests medium expressions in the FormulaEvaluator
            medium();
            Console.WriteLine("");


            // Tests reversed medium expressions in the FormulaEvaluator
            mediumReversed();
            Console.WriteLine("");


            // Tests basic variable expressions in the FormulaEvaluator
            variablesBasic();
            Console.WriteLine("");


            // Tests medium variable expressions in the FormulaEvaluator
            variablesMedium();
            Console.WriteLine("");


            // Tests random expressions without variables in the FormulaEvaluator
            noVariablesRandom();
            Console.WriteLine("");


            // Tests random expressions with variables in the FormulaEvaluator
            variablesRandom();
            Console.WriteLine("");


            // Tests order of operation expressions in the FormulaEvaluator
            orderOfOperation();
            Console.WriteLine("");

        }





        /// <summary>
        /// Method to run the error tests
        /// </summary>
        public static void errors()
        {
            // Tests that a null expression throws an exception.
            try
            {
                Evaluator.Evaluate(null, null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #1 correct!");
                Console.WriteLine("");
            }


            // Tests that an empty expression throws an exception.
            try
            {
                Evaluator.Evaluate("", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #2 correct!");
                Console.WriteLine("");
            }


            // Tests that a whitespace expression throws an exception.
            try
            {
                Evaluator.Evaluate(" ", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #3 correct!");
                Console.WriteLine("");
            }


            // Tests that dividing by zero throws an exception.
            try
            {
                Evaluator.Evaluate("5/0", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #4 correct!");
                Console.WriteLine("");
            }


            // Tests that a missing opening parenthesis throws an exception
            try
            {
                Evaluator.Evaluate("5+5)", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #5 correct!");
                Console.WriteLine("");
            }


            // Tests that a missing value throws an exception for addition/subtraction
            try
            {
                Evaluator.Evaluate("5+", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #6 correct!");
                Console.WriteLine("");
            }


            // Tests that a missing value throws an exception for multiplication/division
            try
            {
                Evaluator.Evaluate("5*", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #7 correct!");
                Console.WriteLine("");
            }


            // Tests that two missing values throws an exception for addition/subtraction
            try
            {
                Evaluator.Evaluate("+", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #8 correct!");
                Console.WriteLine("");
            }


            // Tests that two missing values throws an exception for multiplication/division
            try
            {
                Evaluator.Evaluate("*", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #9 correct!");
                Console.WriteLine("");
            }


            // Tests that a missing value throws an exception for multiplication/divison when evaluating a number
            try
            {
                Evaluator.Evaluate("*1", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #10 correct!");
                Console.WriteLine("");
            }

            // Tests that a missing value throws an exception for addition/subtraction when evaluating a number
            try
            {
                Evaluator.Evaluate("+1", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #11 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown when getting the value of an unknown variable using a delegate
            try
            {
                Evaluator.Evaluate("A1*E1", getVariableValue);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #12 correct!");
                Console.WriteLine("");
            }

            // Tests that an exception is thrown when getting the value of an unknown variable using a lambda
            try
            {
                Evaluator.Evaluate("A1*X1", (x) => throw new ArgumentException("Unknown variable."));
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #13 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown when getting the value of an invalid variable
            try
            {
                Evaluator.Evaluate("A1B*A1", getVariableValue);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #14 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown when getting the value of an invalid variable containing symbols
            try
            {
                Evaluator.Evaluate("A$1*A1", getVariableValue);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #15 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown when there are two operators
            try
            {
                Evaluator.Evaluate("1++1", getVariableValue);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #16 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown if a multiplication/division operator is the last on the stack
            try
            {
                Evaluator.Evaluate("*(1+1)", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #17 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown if there is more than one value left on the stack
            try
            {
                Evaluator.Evaluate("(1+1)2", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #18 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown if the expression is parenthesis containing whitespace
            try
            {
                Evaluator.Evaluate("( )", null);
            }
            catch(ArgumentException e)
            {
                Console.WriteLine("Errors #19 correct!");
                Console.WriteLine("");
            }


            // Tests that an exception is thrown if the expression is empty parenthesis
            try
            {
                Evaluator.Evaluate("()", null);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Errors #20 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the whitespace without parenthesis tests
        /// </summary>
        public static void whitespaceNoParenthesis()
        {
            // Tests that simple addition works correctly with whitespace and no parenthesis
            if (Evaluator.Evaluate("5 + 5", null) == 10)
            {
                Console.WriteLine("Whitespace no parenthesis #1 correct!");
                Console.WriteLine("");
            }


            // Tests that simple subtraction works correctly with whitespace and no parenthesis
            if (Evaluator.Evaluate("5 - 5", null) == 0)
            {
                Console.WriteLine("Whitespace no parenthesis #2 correct!");
                Console.WriteLine("");
            }


            // Tests that simple multiplication works correctly with whitespace and no parenthesis
            if (Evaluator.Evaluate("5 * 5", null) == 25)
            {
                Console.WriteLine("Whitespace no parenthesis #3 correct!");
                Console.WriteLine("");
            }


            // Tests that simple division works correctly with whitespace and no parenthesis
            if (Evaluator.Evaluate("5 / 5", null) == 1)
            {
                Console.WriteLine("Whitespace no parenthesis #4 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the whitespace with parenthesis tests
        /// </summary>
        public static void whitespaceParenthesis()
        {
            // Tests that simple addition works correctly with whitespace and parenthesis
            if (Evaluator.Evaluate("(5 + 5)", null) == 10)
            {
                Console.WriteLine("Whitespace parenthesis #1 correct!");
                Console.WriteLine("");
            }


            // Tests that simple subtraction works correctly with whitespace and parenthesis
            if (Evaluator.Evaluate("(5 - 5)", null) == 0)
            {
                Console.WriteLine("Whitespace parenthesis #2 correct!");
                Console.WriteLine("");
            }


            // Tests that simple multiplication works correctly with whitespace and parenthesis
            if (Evaluator.Evaluate("(5 * 5)", null) == 25)
            {
                Console.WriteLine("Whitespace parenthesis #3 correct!");
                Console.WriteLine("");
            }


            // Tests that simple division works correctly with whitespace and parenthesis
            if (Evaluator.Evaluate("(5 / 5)", null) == 1)
            {
                Console.WriteLine("Whitespace parenthesis #4 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the basic tests
        /// </summary>
        public static void basics()
        {
            // Tests that simple addition works correctly.
            if (Evaluator.Evaluate("5+5", null) == 10)
            {
                Console.WriteLine("Basics #1 correct!");
                Console.WriteLine("");
            }


            // Tests that simple subtration works correctly.
            if (Evaluator.Evaluate("5-5", null) == 0)
            {
                Console.WriteLine("Basics #2 correct!");
                Console.WriteLine("");
            }


            // Tests that simple multiplication works correctly.
            if (Evaluator.Evaluate("5*5", null) == 25)
            {
                Console.WriteLine("Basics #3 correct!");
                Console.WriteLine("");
            }


            // Tests that simple division works correctly.
            if (Evaluator.Evaluate("5/5", null) == 1)
            {
                Console.WriteLine("Basics #4 correct!");
                Console.WriteLine("");
            }


            // Tests that integer division works correctly.
            if (Evaluator.Evaluate("7/4", null) == 1)
            {
                Console.WriteLine("Basics #5 correct!");
                Console.WriteLine("");
            }


            // Tests that a single value is returned as the answer
            if(Evaluator.Evaluate("1", null) == 1)
            {
                Console.WriteLine("Basics #6 correct!");
                Console.WriteLine("");
            }


            // Tests that parenthesis containing a single value is returned as the answer
            if(Evaluator.Evaluate("(2)", null) == 2)
            {
                Console.WriteLine("Basics #7 correct!");
                Console.WriteLine("");
            }


            // Tests that nested expressions work correctly
            if(Evaluator.Evaluate("(1+(2+(2+2)))", null) == 7)
            {
                Console.WriteLine("Basics #8 correct!");
                Console.WriteLine("");
            }


            // Tests that nested expressions work correctly with all operators
            if (Evaluator.Evaluate("(1+(6-(2*(4/2))))", null) == 3)
            {
                Console.WriteLine("Basics #9 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the medium tests
        /// </summary>
        public static void medium()
        {
            // Tests that addition parenthesis work correctly with addition.
            if (Evaluator.Evaluate("(5+5)+5", null) == 15)
            {
                Console.WriteLine("Medium #1 correct!");
                Console.WriteLine("");
            }


            // Tests that addition parenthesis work correctly with subtraction.
            if (Evaluator.Evaluate("(5+5)-5", null) == 5)
            {
                Console.WriteLine("Medium #2 correct!");
                Console.WriteLine("");
            }


            // Tests that addition parenthesis work correctly with multiplication.
            if (Evaluator.Evaluate("(5+5)*5", null) == 50)
            {
                Console.WriteLine("Medium #3 correct!");
                Console.WriteLine("");
            }


            // Tests that addition parenthesis work correctly with division.
            if (Evaluator.Evaluate("(5+5)/5", null) == 2)
            {
                Console.WriteLine("Medium #4 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction parenthesis work correctly with addition.
            if (Evaluator.Evaluate("(5-5)+5", null) == 5)
            {
                Console.WriteLine("Medium #5 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction parenthesis work correctly with subtraction.
            if (Evaluator.Evaluate("(5-5)-5", null) == -5)
            {
                Console.WriteLine("Medium #6 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction parenthesis work correctly with multiplication.
            if (Evaluator.Evaluate("(5-5)*5", null) == 0)
            {
                Console.WriteLine("Medium #7 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction parenthesis work correctly with division.
            if (Evaluator.Evaluate("(5-5)/5", null) == 0)
            {
                Console.WriteLine("Medium #8 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication parenthesis work correctly with addition.
            if (Evaluator.Evaluate("(5*5)+5", null) == 30)
            {
                Console.WriteLine("Medium #9 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication parenthesis work correctly with subtraction.
            if (Evaluator.Evaluate("(5*5)-5", null) == 20)
            {
                Console.WriteLine("Medium #10 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication parenthesis work correctly with multiplication.
            if (Evaluator.Evaluate("(5*5)*5", null) == 125)
            {
                Console.WriteLine("Medium #11 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication parenthesis work correctly with division.
            if (Evaluator.Evaluate("(5*5)/5", null) == 5)
            {
                Console.WriteLine("Medium #12 correct!");
                Console.WriteLine("");
            }


            // Tests that division parenthesis work correctly with addition.
            if (Evaluator.Evaluate("(5/5)+5", null) == 6)
            {
                Console.WriteLine("Medium #13 correct!");
                Console.WriteLine("");
            }


            // Tests that division parenthesis work correctly with subtraction.
            if (Evaluator.Evaluate("(5/5)-5", null) == -4)
            {
                Console.WriteLine("Medium #14 correct!");
                Console.WriteLine("");
            }


            // Tests that division parenthesis work correctly with multiplication.
            if (Evaluator.Evaluate("(5/5)*5", null) == 5)
            {
                Console.WriteLine("Medium #15 correct!");
                Console.WriteLine("");
            }


            // Tests that division parenthesis work correctly with division.
            if (Evaluator.Evaluate("(5/5)/5", null) == 0)
            {
                Console.WriteLine("Medium #16 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the reversed medium tests
        /// </summary>
        public static void mediumReversed()
        {
            // Tests that addition works correctly with addition parenthesis.
            if (Evaluator.Evaluate("5+(5+5)", null) == 15)
            {
                Console.WriteLine("Medium reversed #1 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction works correctly with addition parenthesis.
            if (Evaluator.Evaluate("5-(5+5)", null) == -5)
            {
                Console.WriteLine("Medium reversed #2 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication works correctly with addition parenthesis.
            if (Evaluator.Evaluate("5*(5+5)", null) == 50)
            {
                Console.WriteLine("Medium reversed #3 correct!");
                Console.WriteLine("");
            }


            // Tests that division works correctly with addition parenthesis.
            if (Evaluator.Evaluate("5/(5+5)", null) == 0)
            {
                Console.WriteLine("Medium reversed #4 correct!");
                Console.WriteLine("");
            }


            // Tests that addition works correctly with subtraction parenthesis.
            if (Evaluator.Evaluate("5+(5-5)", null) == 5)
            {
                Console.WriteLine("Medium reversed #5 correct!");
                Console.WriteLine("");
            }

            // Tests that subtraction works correctly with subtraction parenthesis.
            if (Evaluator.Evaluate("5-(5-5)", null) == 5)
            {
                Console.WriteLine("Medium reversed #6 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication works correctly with subtraction parenthesis.
            if (Evaluator.Evaluate("(5-5)*5", null) == 0)
            {
                Console.WriteLine("Medium reversed #7 correct!");
                Console.WriteLine("");
            }


            // Tests that division works correctly with subtraction parenthesis.
            if (Evaluator.Evaluate("5/(5-4)", null) == 5)
            {
                Console.WriteLine("Medium reversed #8 correct!");
                Console.WriteLine("");
            }


            // Tests that addition works correctly with multiplication parenthesis.
            if (Evaluator.Evaluate("5+(5*5)", null) == 30)
            {
                Console.WriteLine("Medium reversed #9 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction works correctly with multiplication parenthesis.
            if (Evaluator.Evaluate("5-(5*5)", null) == -20)
            {
                Console.WriteLine("Medium reversed #10 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication works correctly with multiplication parenthesis.
            if (Evaluator.Evaluate("5*(5*5)", null) == 125)
            {
                Console.WriteLine("Medium reversed #11 correct!");
                Console.WriteLine("");
            }


            // Tests that division works correctly with multiplication parenthesis.
            if (Evaluator.Evaluate("(5*5)/5", null) == 5)
            {
                Console.WriteLine("Medium reversed #12 correct!");
                Console.WriteLine("");
            }


            // Tests that addition works correctly with division parenthesis.
            if (Evaluator.Evaluate("5+(5/5)", null) == 6)
            {
                Console.WriteLine("Medium reversed #13 correct!");
                Console.WriteLine("");
            }


            // Tests that subtraction works correctly with division parenthesis.
            if (Evaluator.Evaluate("5-(5/5)", null) == 4)
            {
                Console.WriteLine("Medium reversed #14 correct!");
                Console.WriteLine("");
            }


            // Tests that multiplication works correctly with division parenthesis.
            if (Evaluator.Evaluate("5*(5/5)", null) == 5)
            {
                Console.WriteLine("Medium reversed #15 correct!");
                Console.WriteLine("");
            }


            // Tests that division works correctly with division parenthesis.
            if (Evaluator.Evaluate("5/(5/5)", null) == 5)
            {
                Console.WriteLine("Medium reversed #16 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the basic variable tests
        /// </summary>
        public static void variablesBasic()
        {
            // Tests that simple variable addition works correctly
            if (Evaluator.Evaluate("A1+A1", getVariableValue) == 10)
            {
                Console.WriteLine("Variables basic #1 correct!");
                Console.WriteLine("");
            }


            // Tests that simple variable subtraction works correctly
            if (Evaluator.Evaluate("A1-A1", getVariableValue) == 0)
            {
                Console.WriteLine("Variables basic #2 correct!");
                Console.WriteLine("");
            }


            // Tests that simple variable multiplication works correctly
            if (Evaluator.Evaluate("A1*A1", getVariableValue) == 25)
            {
                Console.WriteLine("Variables basic #3 correct!");
                Console.WriteLine("");
            }


            // Tests that simple variable division works correctly
            if (Evaluator.Evaluate("A1/A1", getVariableValue) == 1)
            {
                Console.WriteLine("Variables basic #4 correct!");
                Console.WriteLine("");
            }


            // Tests that variable addition works correctly with long variables
            if (Evaluator.Evaluate("AAA111 + AAA111", (X) => 10) == 20)
            {
                Console.WriteLine("Variables basic #5 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the medium variable tests
        /// </summary>
        public static void variablesMedium()
        {
            // Tests that medium variable addition and multiplication works correctly
            if(Evaluator.Evaluate("(A1+A1)*B1", getVariableValue) == 100)
            {
                Console.WriteLine("Variables medium #1 correct!");
                Console.WriteLine("");
            }


            // Tests that medium variable subtraction and division works correctly
            if (Evaluator.Evaluate("(A1-A1)/2", getVariableValue) == 0)
            {
                Console.WriteLine("Variables medium #2 correct!");
                Console.WriteLine("");
            }


            // Tests that variable multiplication and addition works correctly
            if (Evaluator.Evaluate("(A1*A1)+5", getVariableValue) == 30)
            {
                Console.WriteLine("Variables medium #3 correct!");
                Console.WriteLine("");
            }


            // Tests that variable multiplication and subtraction works correctly
            if (Evaluator.Evaluate("(A1*A1)-15", getVariableValue) == 10)
            {
                Console.WriteLine("Variables medium #4 correct!");
                Console.WriteLine("");
            }


            // Tests that variable division and multiplication works correctly
            if (Evaluator.Evaluate("(B1/A1)-1", getVariableValue) == 1)
            {
                Console.WriteLine("Variables medium #5 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the random tests without variables
        /// </summary>
        public static void noVariablesRandom()
        {
            // Tests addition, division, and subtraction
            if(Evaluator.Evaluate("5+10/2-2", null) == 8)
            {
                Console.WriteLine("No variables random #1 correct!");
                Console.WriteLine("");
            }


            // Tests addition, division, subtraction
            if(Evaluator.Evaluate("(5+3)/(4-2)", null) == 4)
            {
                Console.WriteLine("No variables random #2 correct!");
                Console.WriteLine("");
            }


            // Tests division, addition, subtraction, and multiplication
            if (Evaluator.Evaluate("(15/3)+(2-1)*3", null) == 8)
            {
                Console.WriteLine("No variables random #3 correct!");
                Console.WriteLine("");
            }


            // Tests subtraction, addition, division, multiplication
            if(Evaluator.Evaluate("(4-2)+(2/2)*3", null) == 5)
            {
                Console.WriteLine("No variables random #4 correct!");
                Console.WriteLine("");
            }


            // Tests division, addition, subtraction, multiplication, addition
            if(Evaluator.Evaluate("(10/2)+(4-3)*(2+2)", null) == 9)
            {
                Console.WriteLine("No variables random #5 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the random tests with variables
        /// </summary>
        public static void variablesRandom()
        {
            // Tests multiplication, division, addition using a lambda expression that returns 10 for any input string
            if (Evaluator.Evaluate("(X1*2)/(X1-0)", (x) => 10) == 2)
            {
                Console.WriteLine("Variables random #1 correct!");
                Console.WriteLine("");
            }


            // Tests division, multiplication using a lambda expression that returns 5 for any input string
            if(Evaluator.Evaluate("(X1/X1)*2", (x) => 5) == 2)
            {
                Console.WriteLine("Variables random #2 correct!");
                Console.WriteLine("");
            }


            // Tests addition, division, multiplication, subtraction
            if(Evaluator.Evaluate("(A1+A1)/B1+(C1/3)*2", getVariableValue) == 11)
            {
                Console.WriteLine("Variables random #3 correct!");
                Console.WriteLine("");
            }


            // Tests addition, multiplication, subtraction, subtraction
            if (Evaluator.Evaluate("(A1+C1)*(C1-A1)-5", getVariableValue) == 195)
            {
                Console.WriteLine("Variables random #4 correct!");
                Console.WriteLine("");
            }


            // Tests addition, multiplication, subtraction, division
            if (Evaluator.Evaluate("2+(A1*2)-(B1/A1)", getVariableValue) == 10)
            {
                Console.WriteLine("Variables random #5 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to run the order of operation tests
        /// </summary>
        public static void orderOfOperation()
        {
            // Tests order of operation with addition and multiplication
            if (Evaluator.Evaluate("5+5*2", null) == 15)
            {
                Console.WriteLine("Order of operation #1 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with multiplication and addition
            if (Evaluator.Evaluate("5*5+2", null) == 27)
            {
                Console.WriteLine("Order of operation #2 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with division and addition
            if (Evaluator.Evaluate("5/5+2", null) == 3)
            {
                Console.WriteLine("Order of operation #3 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with multiplication and division
            if (Evaluator.Evaluate("5*2/2", null) == 5)
            {
                Console.WriteLine("Order of operation #4 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with division and subtraction
            if (Evaluator.Evaluate("20/10-1", null) == 1)
            {
                Console.WriteLine("Order of operation #5 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with addition and subtraction
            if (Evaluator.Evaluate("20+5-15", null) == 10)
            {
                Console.WriteLine("Order of operation #6 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with multiplication and division
            if (Evaluator.Evaluate("20*10/20", null) == 10)
            {
                Console.WriteLine("Order of operation #7 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with multiplication, subtraction, and division
            if (Evaluator.Evaluate("1*8-4/2", null) == 6)
            {
                Console.WriteLine("Order of operation #8 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with division, addition, subtraction, and multiplication
            if (Evaluator.Evaluate("10/10+4-3*2", null) == -1)
            {
                Console.WriteLine("Order of operation #9 correct!");
                Console.WriteLine("");
            }


            // Tests order of operation with addition, multiplication, addition, division
            if (Evaluator.Evaluate("5+10/5+90/10", null) == 16)
            {
                Console.WriteLine("Order of operation #10 correct!");
                Console.WriteLine("");
            }
        }





        /// <summary>
        /// Method to test getting the value of a variable (delegate)
        /// </summary>
        /// <param name="variable"> Variable to get the value of </param>
        /// <returns> The value of the variable </returns>
        public static int getVariableValue(String variable)
        {
            Dictionary<string, int> variables = new Dictionary<string, int>();
            variables.Add("A1", 5);
            variables.Add("B1", 10);
            variables.Add("C1", 15);
            variables.Add("D1", 20);

            if (variables.ContainsKey(variable)){
                return variables[variable];
            }
            else
            {
                // Invalid variable
                throw new ArgumentException("Unknown variable.");
            }
        }
    }
}
