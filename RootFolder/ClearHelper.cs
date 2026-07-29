using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vulcanizing_Shop.RootFolder
{
    internal class ClearHelper
    {
        public static void ClearText(params TextBox[] textBoxes)   
        {
            foreach (var tb in textBoxes)
            {
                tb.Clear();
            }


        }
    }
}
