using System.Text.RegularExpressions;

namespace FormulaEvaluator {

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
    /// This library class evaluates non-negative integer arithmetic expressions for my Spreadsheet program.
    /// Supports variable value retrieval through the use of a delegate variable passed into the Evaluate method.
    /// 
    /// </summary>
    public class Evaluator
    {
        /// <summary>
        /// Delegate variable to be passed into the Evaluate method for variable value retrieval
        /// </summary>
        /// <param name="variable"> Variable to return the value of </param>
        /// <returns> The value of the variable </returns>
        public delegate int Lookup(string variable);





        /// <summary>
        /// Helper method to check whether an addition/subtraction operator is already on 
        /// the stack, pushes the result of the operation if it can be performed.
        /// </summary>
        /// <param name="val"> Stack of value tokens </param>
        /// <param name="op"> Stack of operator tokens </param>
        /// <exception cref="ArgumentException"> Insufficient number of values to perform operation </exception>
        public static void checkAddSub(Stack<int> val, Stack<string> op)
        {
            if (op.checkTopAS())
            {
                if (val.Count < 2)
                {
                    throw new ArgumentException("Invalid expression: insufficient number of values to perform operation.");
                }

                int second = val.Pop();
                int first = val.Pop();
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
        /// Helper method to check whether a multiplication/division operator is already on 
        /// the stack, pushes the result of the operation if it can be performed.
        /// </summary>
        /// <param name="val"> Stack of value tokens </param>
        /// <param name="op"> Stack of operator tokens </param>
        /// <exception cref="ArgumentException"> Insufficient number of values to perform operation, Can't divide by zero </exception>
        public static void checkMultDiv(Stack<int> val, Stack<string> op)
        {
            if (op.checkTopMD())
            {
                if (val.Count < 2)
                {
                    throw new ArgumentException("Invalid expression: insufficient number of values to perform operation.");
                }

                int second = val.Pop();
                int first = val.Pop();
                string function = op.Pop();

                if (function == "*")
                {
                    val.Push(first * second);
                }
                else if (function == "/")
                {
                    if(second == 0)
                    {
                        throw new ArgumentException("Invalid expression: can't divide by zero.");
                    }

                    val.Push(first / second);
                }
            }
        }





        /// <summary>
        /// Helper method to check whether a multiplication/division operator is already on 
        /// the stack, pushes the result of the operation if it can be performed.
        /// </summary>
        /// <param name="val"> Stack of value tokens </param>
        /// <param name="op"> Stack of operator tokens </param>
        /// <param name="value"> Value to perform the operation with </param>
        /// <exception cref="ArgumentException"> Value stack empty, Can't divide by zero </exception>
        public static void checkMultDivVal(Stack<int> val, Stack<string> op, int value)
        {
            if (op.checkTopMD())
            {
                if (val.Count == 0)
                {
                    throw new ArgumentException("Invalid expression: Value stack empty.");
                }

                int first = val.Pop();
                string function = op.Pop();

                if (function == "*")
                {
                    val.Push(first * value);

                }
                else if (function == "/")
                {
                    if (value == 0)
                    {
                        throw new ArgumentException("Invalid expression: can't divide by zero.");
                    }

                    val.Push(first / value);
                }
            }
            else
            {

                // If no (multiplication/division) operators on stack, push value
                val.Push(value);

            }
        }





        /// <summary>
        /// This method evaluates non-negative integer arithmetic expressions (including variables) written in standard infix notation.
        /// </summary>
        /// <param name="expression"> A non-negative integer arithmetic expression written in standard infix notation including variables </param>
        /// <param name="variableEvaluator"> A delegate variable for variable value retrieval </param>
        /// <returns> The final answer to the expression </returns>
        /// <exception cref="ArgumentException"> Can't evaluate an empty expression, Missing opening parenthesis, No final answer </exception>
        public static int Evaluate(string expression, Lookup variableEvaluator)
        {
            if(expression == null || expression == " ")
            {
                throw new ArgumentException("Invalid expression: can't evaluate an empty expression.");
            }

            // Value and operator stacks to push the tokens onto
            Stack<int> val = new ();
            Stack<string> op = new ();

            // Splits the expression into tokens
            string[] tokens = Regex.Split(expression, "(\\()|(\\))|(-)|(\\+)|(\\*)|(/)");

            int num;
            
            for(int i = 0; i < tokens.Length; i++)
            {
                // Current token to evaluate
                string currentToken = tokens[i].Trim() ;

                // Pushes tokens onto value/operator stacks and performs operations
                if (currentToken == "(")
                {

                    op.Push(currentToken);

                }
                else if (currentToken == ")")
                {

                    // Checks for an addition/subtraction operator, pushes result of operation
                    checkAddSub(val, op);

                    if(op.Count == 0 || !(op.Peek() == "("))
                    {
                        throw new ArgumentException("Invalid expression: Missing opening parenthesis.");
                    }
                    else if(op.Peek() == "(")
                    {
                        op.Pop();
                    }

                    // Checks for a multiplication/division operator, pushes result of operation
                    checkMultDiv(val, op);

                }
                else if (currentToken == "*")
                {

                    op.Push(currentToken);

                }
                else if (currentToken == "/")
                {

                    op.Push(currentToken);

                }
                else if (currentToken == "+")
                {

                    checkAddSub(val, op);

                    // Push addition operator onto operator stack
                    op.Push(currentToken);

                }
                else if (currentToken == "-")
                {

                    checkAddSub(val, op);

                    // Push subtraction operator onto operator stack
                    op.Push(currentToken);

                }
                else if (Int32.TryParse(currentToken, out num))
                {

                    checkMultDivVal(val, op, num);

                }
                else if(currentToken.Length > 0 && char.IsLetter(currentToken, 0))
                {

                    bool number = false;
                    for(int j = 1; j < currentToken.Length; j++)
                    {
                        if(char.IsDigit(currentToken, j) && !number)
                        {
                            number = true;
                        }
                        else if((char.IsLetter(currentToken, j) && number) || (!char.IsLetterOrDigit(currentToken, j)))
                        {
                            // Invalid variable name
                            throw new ArgumentException("Invalid variable.");
                        }
                    }

                    if(number == false)
                    {
                        // Invalid variable name
                        throw new ArgumentException("Invalid variable.");
                    }

                    // Gets variable value
                    int value = variableEvaluator.Invoke(currentToken);
                    checkMultDivVal(val, op, value);

                }
            }

            int answer = 0;

            // Final answer
            if (op.Count == 0 && val.Count == 1)
            {

                answer = val.Pop();

            }
            else if (op.Count == 0 && val.Count != 1)
            {
                throw new ArgumentException("Invalid expression: no final answer.");
            }
            else if (op.Count == 1)
            {

                if (val.Count != 2)
                {
                    throw new ArgumentException("Invalid expression: no final answer.");
                }

                Evaluator.checkAddSub(val, op);
                answer = val.Pop();

            }
            else
            {
                throw new ArgumentException("Invalid expression: no final answer.");
            }

            return answer;
        }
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
