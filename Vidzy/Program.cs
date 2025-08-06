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

            dbContext.AddVideo("Superman Class", new DateTime(2025, 7, 02), "Action", (int)Classification.Silver);

            dbContext.AddVideo("Fantastic Four Class", new DateTime(2025, 7, 25), "Action", (int)Classification.Gold);

            dbContext.AddVideo("Scream Class", new DateTime(2000, 7, 15), "Horror", (int)Classification.Platinum);

        }
    }
}
