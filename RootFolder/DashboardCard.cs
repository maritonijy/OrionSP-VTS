using System.Drawing;
using System.Windows.Forms;

namespace Vulcanizing_Shop.RootFolder
{
    internal sealed class DashboardCard : Panel
    {
        public DashboardCard(string title, string value, string note, Color accent)
        {
            BackColor = AppTheme.Surface;
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(0, 0, 14, 0);
            Padding = new Padding(18, 14, 18, 12);
            Width = 214;
            Height = 126;

            var accentBar = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 5 };
            var titleLabel = new Label
            {
                AutoSize = true,
                Text = title.ToUpperInvariant(),
                ForeColor = AppTheme.MutedText,
                Font = new Font("Segoe UI Semibold", 8.5F),
                Location = new Point(20, 16)
            };
            var valueLabel = new Label
            {
                AutoSize = true,
                Text = value,
                ForeColor = AppTheme.Text,
                Font = new Font("Segoe UI Semibold", 24F),
                Location = new Point(18, 36)
            };
            var noteLabel = new Label
            {
                AutoSize = true,
                Text = note,
                ForeColor = AppTheme.MutedText,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(20, 91)
            };

            Controls.Add(noteLabel);
            Controls.Add(valueLabel);
            Controls.Add(titleLabel);
            Controls.Add(accentBar);
        }
    }
}
