using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpAssignment
{
    class Program
    {

        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
            Console.WriteLine("║                      20 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");

            #region Question 1: Regions
            // Q: What is the purpose of #region and #endregion directives?
            /* A: They are used to organize code by allowing developers to collapse or expand 
               specific blocks of code in the IDE. This makes large files more readable. */
            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // Q: Difference between explicit and implicit declaration?

            // EXPLICIT: Specify the type clearly.
            int explicitNumber = 10;

            // IMPLICIT: Use 'var', compiler determines the type.
            var implicitNumber = 10; // Compiler infers this as an int.
            #endregion

            #region Question 3: Constants
            // Q: Syntax and why use them?
            const double PI = 3.14159;
            /* A: Use constants for values that never change. They prevent accidental 
               modification and can improve performance. */
            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // Q: Explain the difference with examples.
            /* A: classField (above) is class-level; it's accessible by any method in the class.
               Inside Main, 'methodVar' is method-level; it only exists within Main. */
            int methodVar = 50;
            #endregion

            #region Question 5: Block-level Scope
            // Q: What is block-level scope?
            /* A: A variable declared inside { } (like in an 'if' or 'for') is only accessible there. */
            if (true)
            {
                int blockVar = 99;
                Console.WriteLine(blockVar); // Works
            }
            // Console.WriteLine(blockVar); // Error: blockVar does not exist here.
            #endregion

            #region Question 6: Variable Lifetime - Local vs Static
            /* A: Local Variables: Live only while the method is executing.
               Static Variables: Live as long as the application is running. */
            #endregion

            #region Question 7: Garbage Collector
            /* A: The GC is an automatic memory manager. it tracks objects on the Heap and 
               deletes them when no references to them remain to free up memory. */
            #endregion

            #region Question 8: Variable Shadowing
            /* A: Shadowing occurs when a variable in an inner scope has the same name as 
               one in an outer scope. C# allows shadowing class fields with local variables, 
               but not local variables within nested blocks in the same method. */
            #endregion

            #region Question 9: C# Naming Rules
            /* 1. Must start with a letter or underscore. 2. No digits at the start. 
               3. No spaces. 4. No reserved keywords (unless using @). 5. Case-sensitive. */
            #endregion

            #region Question 10: Naming Conventions
            /* (a) Local Variables: camelCase (e.g., userAge).
               (b) Class Names: PascalCase (e.g., MyClass).
               (c) Constants: PascalCase (e.g., MaxValue). */
            #endregion

            #region Question 11: Error Types
            /* 1. Syntax Error: Code grammar mistake (missing ;).
               2. Runtime Error: Crashes during execution (Divide by zero).
               3. Logical Error: Runs but gives wrong results (2+2=5). */
            #endregion

            #region Question 13: try-catch-finally
            /* A: The 'finally' block executes regardless of whether an exception occurred or not. */
            try
            {
                int x = 0;
                int y = 5 / x;
            }
            catch (Exception)
            {
                Console.WriteLine("Error caught.");
            }
            finally
            {
                Console.WriteLine("Cleanup code here.");
            }
            #endregion

            #region Question 17: Stack and Heap Memory
            /* A: Stack: Fast, small memory for Value Types (int, double) and reference pointers.
               Heap: Large memory for Reference Types (Objects, Strings). */

            #endregion

            #region Question 19: Object in C#
            /* A: 'System.Object' is the base class for everything. Inherited methods include:
               ToString(), Equals(), GetHashCode(), and GetType(). */
            #endregion
        }
    }
}










