using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSHARP_UPR4
{
    internal class Contact
    {
        private string name;
        public string Name
        {
            get { return name; }
            set
            {
                if (value == null)
                {
                    name = "userXXXX";
                }
                else
                {
                    name = value;
                }
            }
        }
    }
}
