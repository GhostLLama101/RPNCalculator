using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace RPNEvaluator
{

    public class RPNEvaluator
    {
        private static int applyOperation(string token, int a, int b)
        {
            int _sol;
            switch (token)
            {
                case "+":
                    _sol = a + b;
                    break;
                case "-":
                    _sol = a - b;
                    break;
                case "*":
                    _sol = a * b;
                    break;
                case "/": // if you devide be zero it sould not work                       
                    if (b == 0) throw new DivideByZeroException("Cannot divide by zero");
                    _sol = a / b;
                    break;
                case "%":
                    _sol = a % b;
                    break;
                default:
                    throw new InvalidOperationException("invald opperation");
            }
            return _sol;
        }

        private static float applyOperation(string token, float a, float b)
        {
            float _sol;
            switch (token)
            {
                case "+":
                    _sol = a + b;
                    break;
                case "-":
                    _sol = a - b;
                    break;
                case "*":
                    _sol = a * b;
                    break;
                case "/": // if you devide be zero it sould not work                       
                    if (b == 0) throw new DivideByZeroException("Cannot divide by zero");
                    _sol = a / b;
                    break;
                case "%":
                    _sol = a % b;
                    break;
                default:
                    throw new FormatException("invald opperation or not in dictionary");
            }
            return _sol;
        }

        public static int Evaluate(string text, Dictionary<string, int> dict) // this takes in a dictionary of variables like x and y and takes in a string that needs to be tokenized and then pushed on to a stack
        {
            Stack<int> stack = new Stack<int>();    // new stack ready
            Dictionary<string, int> variables;      // new dictionary ready if needed
            if (dict != null) { variables = dict; }
            else { variables = new Dictionary<string, int>(); }

            string[] tokens = text.Split(' ');
            string[] operations = { "+", "-", "/", "*", "%" };
            // go through the string in tokens and add them to the stack
            foreach (string token in tokens)
            {
                // check if the varibale dictionary is not empty 
                if (variables != null && variables.ContainsKey(token))
                {
                    stack.Push(variables[token]);
                    continue;
                }
                else if (operations.Contains(token))
                {
                    int b = stack.Pop(); // 2
                    int a = stack.Pop(); // 1 1/2 = 0
                    stack.Push(applyOperation(token, a, b));
                }
                else
                {
                    stack.Push(int.Parse(token));
                }
            }
            return stack.Pop(); /// return the value left on the stack
        }

        public static float Evaluatef(string text, Dictionary<string, float> dict)
        {
            Stack<float> stack = new Stack<float>();    // new stack ready
            Dictionary<string, float> variables;        // new dictionary ready if needed
            if (dict != null) { variables = dict; }
            else { variables = new Dictionary<string, float>(); }
            string[] tokens = text.Split(' ');              // go through the string in tokens and add them to the stack
            string[] operations = { "+", "-", "/", "*", "%" };   // go through the string in tokens and add them to the stack
            foreach (string token in tokens)
            {
                // check if the varibale dictionary is not empty 
                if (variables != null && variables.ContainsKey(token))
                {
                    stack.Push(variables[token]);
                    continue;
                }
                else if (operations.Contains(token))
                {
                    float b = stack.Pop();
                    float a = stack.Pop();
                    stack.Push(applyOperation(token, a, b));
                }
                else
                {
                    stack.Push(float.Parse(token));
                }
            }
            return stack.Pop(); /// return the value left on the stack
        }

        public static float Evaluatef(string text, Dictionary<string, int> dict)
        {
            Stack<float> stack = new Stack<float>();    // new stack ready
            Dictionary<string, int> variables;          // new dictionary ready if needed
            if (dict != null) { variables = dict; }
            else { variables = new Dictionary<string, int>(); }


            string[] tokens = text.Split(' ');              // go through the string in tokens and add them to the 
            string[] operations = { "+", "-", "/", "*", "%" };   // go through the string in tokens and add them to the stack
            foreach (string token in tokens)
            {
                if (variables != null && variables.ContainsKey(token))  // check if the varibale dictionary is not empty 
                {
                    stack.Push(variables[token]);
                    continue;
                }
                else if (operations.Contains(token))
                {
                    float b = stack.Pop();
                    float a = stack.Pop();
                    stack.Push(applyOperation(token, a, b));
                }
                else
                {
                    stack.Push(float.Parse(token));
                }
            }
            return stack.Pop(); /// return the value left on the stack
        }
    }
}


