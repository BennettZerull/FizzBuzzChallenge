using System;
namespace FizzBuzzChallenge
{
    class Program
    {
        public string FizzBuzz(int number)
        {
            var awnser = "";
            if (number % 3 == 0)
            {
                awnser = "Fizz";
            }
            if (number % 5 == 0)
            {
                awnser += "Buzz";
            }
            return awnser;
        }
    }
}