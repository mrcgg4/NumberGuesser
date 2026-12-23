using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace GuessTheNumber.ClassFolder
{
    public class GameLogic
    {
        private readonly int secretNumber;
        public int MaxNumber { get; }
        public int Attempts { get; set; }
        public GameLogic(int maxNumber, int secretNumber)
        {
            if (maxNumber < 1 || secretNumber < 1 ||
                secretNumber > maxNumber)
                throw new ArgumentException("Неккоретное число");
            MaxNumber = maxNumber;
            this.secretNumber = secretNumber;
        }
        public string Guess(int number)
        {
            if (number < 1 || number > MaxNumber)
                return "Invalid";
            Attempts++;
            if (number == secretNumber)
                return "Correct";

            return number < secretNumber ? "Higher" : "Lower";
        }
    }
}
