namespace TRPIntegriCheck
{
    using static Constants;

    public partial class SettingsForm : Form
    {
        public SettingsForm(int nDispTabIdx)
        {
            InitializeComponent();

            InitializeColorComboBox(cmbPhysical, pointColors);
            InitializeColorComboBox(cmbThreshold1, pointColors);
            InitializeColorComboBox(cmbThreshold2, pointColors);
            InitializeColorComboBox(cmbThreshold3, pointColors);
            InitializeColorComboBox(cmbFinger1, traceColors);
            InitializeColorComboBox(cmbFinger2, traceColors);
            InitializeColorComboBox(cmbFinger3, traceColors);
            InitializeColorComboBox(cmbFinger4, traceColors);
            InitializeColorComboBox(cmbFinger5, traceColors);
            InitializeColorComboBox(cmbFinger6, traceColors);
            InitializeColorComboBox(cmbFinger7, traceColors);
            InitializeColorComboBox(cmbFinger8, traceColors);
            InitializeColorComboBox(cmbFinger9, traceColors);
            InitializeColorComboBox(cmbFinger10, traceColors);

            tabControl1.SelectedIndex = nDispTabIdx;
        }

        //private Color[] pointColors = {
        //    Color.White,
        //    Color.Red,
        //    Color.OrangeRed,
        //    Color.Orange,
        //    Color.Gold,
        //    Color.HotPink,
        //    Color.Purple,
        //    Color.GreenYellow,
        //    Color.Green,
        //    Color.DarkGreen,
        //    Color.Aqua,
        //    Color.Blue,
        //    Color.SteelBlue,
        //    Color.Brown,
        //    Color.Black };

        //private Color[] traceColors = {
        //    Color.Black,
        //    Color.Red,
        //    Color.Orange,
        //    Color.Gold,
        //    Color.HotPink,
        //    Color.Purple,
        //    Color.GreenYellow,
        //    Color.Green,
        //    Color.Aqua,
        //    Color.Blue,
        //    Color.SteelBlue,
        //    Color.Brown };

        private void InitializeColorComboBox(ComboBox comboBox, Color[] colors = null)
        {
            comboBox.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            foreach (Color color in colors)
                comboBox.Items.Add(color);

            comboBox.DrawItem += ComboBox_DrawItem;
        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return; // 防止繪制錯誤

            e.DrawBackground();
            e.DrawFocusRectangle();

            ComboBox comboBox = sender as ComboBox;
            Color itemColor = (Color)comboBox.Items[e.Index];

            // 繪製顏色塊
            using (SolidBrush brush = new SolidBrush(itemColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds.X + 2, e.Bounds.Y + 2, e.Bounds.Height - 4, e.Bounds.Height - 4);
            }

            // 繪製顏色名稱
            using (SolidBrush textBrush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(itemColor.Name, e.Font, textBrush, e.Bounds.Height + 3, e.Bounds.Y + 2);
            }
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            txtThreshold1.Text = Properties.Settings.Default.txtThreshold1.ToString();
            txtThreshold2.Text = Properties.Settings.Default.txtThreshold2.ToString();
            txtThreshold3.Text = Properties.Settings.Default.txtThreshold3.ToString();
            chkPhysical.Checked = Properties.Settings.Default.chkPhysical;
            cmbPhysical.SelectedIndex = Properties.Settings.Default.cmbPhysical;
            cmbThreshold1.SelectedIndex = Properties.Settings.Default.cmbThreshold1;
            cmbThreshold2.SelectedIndex = Properties.Settings.Default.cmbThreshold2;
            cmbThreshold3.SelectedIndex = Properties.Settings.Default.cmbThreshold3;
            cmbFinger1.SelectedIndex = Properties.Settings.Default.cmbFinger1;
            cmbFinger2.SelectedIndex = Properties.Settings.Default.cmbFinger2;
            cmbFinger3.SelectedIndex = Properties.Settings.Default.cmbFinger3;
            cmbFinger4.SelectedIndex = Properties.Settings.Default.cmbFinger4;
            cmbFinger5.SelectedIndex = Properties.Settings.Default.cmbFinger5;
            cmbFinger6.SelectedIndex = Properties.Settings.Default.cmbFinger6;
            cmbFinger7.SelectedIndex = Properties.Settings.Default.cmbFinger7;
            cmbFinger8.SelectedIndex = Properties.Settings.Default.cmbFinger8;
            cmbFinger9.SelectedIndex = Properties.Settings.Default.cmbFinger9;
            cmbFinger10.SelectedIndex = Properties.Settings.Default.cmbFinger10;
        }

        private void SettingsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Properties.Settings.Default.txtThreshold1 = int.Parse(txtThreshold1.Text);
            Properties.Settings.Default.txtThreshold2 = int.Parse(txtThreshold2.Text);
            Properties.Settings.Default.txtThreshold3 = int.Parse(txtThreshold3.Text);
            Properties.Settings.Default.chkPhysical = chkPhysical.Checked;
            Properties.Settings.Default.cmbPhysical = cmbPhysical.SelectedIndex;
            Properties.Settings.Default.cmbThreshold1 = cmbThreshold1.SelectedIndex;
            Properties.Settings.Default.cmbThreshold2 = cmbThreshold2.SelectedIndex;
            Properties.Settings.Default.cmbThreshold3 = cmbThreshold3.SelectedIndex;
            Properties.Settings.Default.cmbFinger1 = cmbFinger1.SelectedIndex;
            Properties.Settings.Default.cmbFinger2 = cmbFinger2.SelectedIndex;
            Properties.Settings.Default.cmbFinger3 = cmbFinger3.SelectedIndex;
            Properties.Settings.Default.cmbFinger4 = cmbFinger4.SelectedIndex;
            Properties.Settings.Default.cmbFinger5 = cmbFinger5.SelectedIndex;
            Properties.Settings.Default.cmbFinger6 = cmbFinger6.SelectedIndex;
            Properties.Settings.Default.cmbFinger7 = cmbFinger7.SelectedIndex;
            Properties.Settings.Default.cmbFinger8 = cmbFinger8.SelectedIndex;
            Properties.Settings.Default.cmbFinger9 = cmbFinger9.SelectedIndex;
            Properties.Settings.Default.cmbFinger10 = cmbFinger10.SelectedIndex;
            Properties.Settings.Default.Save();
        }
    }
}
