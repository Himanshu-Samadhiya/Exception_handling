using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exception_handling
{
    internal class program1
    {
        static void main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a number: ");
                int number = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("You entered: " + number);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Input was not in a valid number format.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: The number entered is too long or too small.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occured: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Execution completed");
            }
        }
    }
}
