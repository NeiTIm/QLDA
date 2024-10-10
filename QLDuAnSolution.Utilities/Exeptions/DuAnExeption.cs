using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLDuAnSolution.Utilities.Exeptions
{
    public class DuAnExeption : Exception
    {
        public DuAnExeption() { }

        public DuAnExeption(string message)
            : base(message) { }

        public DuAnExeption(string message, Exception inner)
            : base(message, inner) { }
    }
}
