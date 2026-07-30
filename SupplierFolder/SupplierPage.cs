using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Vulcanizing_Shop.RootFolder.GridHelpers;

namespace Vulcanizing_Shop.SupplierFolder
{
    public partial class SupplierPanel : UserControl
    {
        public SupplierPanel()
        {
            InitializeComponent();


            //ItemPanel.Controls.Clear();
            //supplierGrid = GridHelper.CreateGrid("Items", "Id ASC");
            //ItemPanel.Controls.Add(itemGrid);

        }

        private void SupplierPanel_Load(object sender, EventArgs e)
        {

        }
    }
}
