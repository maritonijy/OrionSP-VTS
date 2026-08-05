using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vulcanizing_Shop.RootFolder;
using static Vulcanizing_Shop.RootFolder.GridHelpers;

namespace Vulcanizing_Shop.AdvancesFolder
{
    public partial class AdvancedPage : UserControl
    {
        private DataGridView tableGrid;
        public AdvancedPage()
        {
            InitializeComponent();


            AdvancedPanel.Controls.Clear();
            tableGrid = GridHelper.CreateGrid("Advances", "AdvanceID ASC");
            AdvancedPanel.Controls.Add(tableGrid);


            //Load all items immediately


            PlaceHolderHelper.AttachPlaceHolder(SearchItemTextBox, "Enter id or name");

            // Context menu
            GridHelpers.AttachCopyIdContextMenu(tableGrid, "AdvancedID");
        }

        private void AdvancedPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {

        }
    }
}
