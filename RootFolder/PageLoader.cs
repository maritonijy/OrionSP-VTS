using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vulcanizing_Shop.RootFolder
{

    public static class PageLoader
    {
        private static Stack<UserControl> history = new Stack<UserControl>();

        public static void LoadPage(Panel targetPanel, UserControl page)
        {

            targetPanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            targetPanel.Controls.Add(page);

           
        }



    }
}

    
