using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GetNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double dNumerator = GetNumber("Enter the numerator: ");
            double dDenominator = GetNumber("Enter the denominator : ");

            double dAnswer = Divide(dNumerator,dDenominator);

            //char Prompt = IsAnother("Would you like to enter another item: ");
            Console.WriteLine();

            Console.WriteLine("The quontient is "+dAnswer.ToString("0.00"));

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        //private static char IsAnother(string prompt)
        //{
        //    bool isValid;
        //    char cChoice;

        //    do
        //    {
        //        Console.Write(prompt);
        //        isValid=char.TryParse(Console.ReadLine(), out cChoice);
        //        if (cChoice=='Y')
        //        {
        //            double dNumerator = GetNumber("Enter the numerator: ");
        //            double dDenominator = GetNumber("Enter the denominator : ");
        //        }
        //        else
        //        {
        //            isValid = false;    
        //        }
        //    } while (isValid);

        //    return cChoice;
            
                
            
           
        //}
        
        
        

        private static double Divide(double dNumerator, double dDenominator)
        {
           
            
               
            
            
            
                double dDivision = dNumerator / dDenominator;
                return dDivision;
            
           
        }

        private static double GetNumber(string prompt)
        {
            bool isValid;
            double dNumber;
            do
            {
                Console.Write(prompt);
                isValid = double.TryParse(Console.ReadLine(), out dNumber);

                if (isValid==false)
                {
                    Console.WriteLine("Invalid Input...");
                }
                else if (dNumber<0)
                {
                    Console.WriteLine("Please enter a value above 0");
                    isValid = false;
                }
                else if (dNumber==0)
                {
                    Console.WriteLine("ZERO NOO");
                }

            } while (isValid==false);

            return dNumber;
        }
    }
}
