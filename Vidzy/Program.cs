using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vidzy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var dbContext = new VidzyEntities();

            dbContext.AddVideo("Superman Again", new DateTime(2025, 7, 02), "Action");

            dbContext.AddVideo("Fantastic Four Again", new DateTime(2025, 7, 25), "Action");

            dbContext.AddVideo("Scream Again", new DateTime(2000, 7, 15), "Horror");

        }
    }
}
