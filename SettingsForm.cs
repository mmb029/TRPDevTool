namespace TRPIntegriCheck
{
    using static Constants;
    using System.Collections.Specialized;

    public partial class SettingsForm : Form
    {
        public string? SelectedIP { get; private set; }
        public SettingsForm(int nDispTabIdx)
        {
            InitializeComponent();
            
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
            if (e.Index < 0) return;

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

            if (Properties.Settings.Default.IpList == null)
            {
                Properties.Settings.Default.IpList = new System.Collections.Specialized.StringCollection();
                Properties.Settings.Default.Save();
            }

            listBox1.Items.Clear();
            foreach (string ip in Properties.Settings.Default.IpList)
            {
                listBox1.Items.Add(ip);
            }

            if (Properties.Settings.Default.IpList.Count > 0)
            {
                string defaultIP = Properties.Settings.Default.IpList[0];
                txtIP.Text = defaultIP;
                int index = listBox1.Items.IndexOf(defaultIP);
                if (index >= 0)
                    listBox1.SelectedIndex = index;
            }

            string selected = Properties.Settings.Default.SelectedDevice;
            if (selected == "300W") radio300W.Checked = true;
            else if (selected == "YOGA") radioYOGA.Checked = true;
            else if (selected == "TCLVanGogh") radioTCLVanGogh.Checked = true;
        }

        private void SettingsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Properties.Settings.Default.txtThreshold1 = int.Parse(txtThreshold1.Text);
            Properties.Settings.Default.txtThreshold2 = int.Parse(txtThreshold2.Text);
            Properties.Settings.Default.txtThreshold3 = int.Parse(txtThreshold3.Text);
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

            string selected = txtIP.Text.Trim();

            if (!string.IsNullOrEmpty(selected))
            {
                SelectedIP = selected;

                var ipList = Properties.Settings.Default.IpList ?? new StringCollection();
                if (ipList.Contains(selected)) ipList.Remove(selected);
                ipList.Insert(0, selected);

                Properties.Settings.Default.IpList = ipList;
            }

            Properties.Settings.Default.Save();
        }

        private void btnAddOrDelete_Click(object sender, EventArgs e)
        {
            var ipList = Properties.Settings.Default.IpList;

            if (ipList == null)
            {
                ipList = new System.Collections.Specialized.StringCollection();
                Properties.Settings.Default.IpList = ipList;
            }

            if (listBox1.SelectedItem != null)
            {
                string selectedIP = listBox1.SelectedItem.ToString();
                ipList.Remove(selectedIP);
                listBox1.Items.Remove(selectedIP);
                listBox1.ClearSelected();
            }
            else
            {
                string newIP = txtIP.Text.Trim();
                if (!string.IsNullOrEmpty(newIP) && !ipList.Contains(newIP))
                {
                    ipList.Add(newIP);
                    listBox1.Items.Add(newIP);
                }
                txtIP.Clear();
            }

            Properties.Settings.Default.Save();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnAddOrDelete.Text = listBox1.SelectedItem != null ? "Delete" : "Add";
            if (listBox1.SelectedItem != null)
            {
                txtIP.Text = listBox1.SelectedItem.ToString();
            }
        }

        private void DeviceRadio_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                Properties.Settings.Default.SelectedDevice = rb.Text;
                Properties.Settings.Default.Save();
            }
        }
    }
}
