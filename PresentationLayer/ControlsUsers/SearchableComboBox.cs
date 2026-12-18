using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.ControlsUsers
{
    public class SearchableComboBox : UserControl
    {        
        private TextBox txtSearch;
        private Button btnDropdown;
        private Button btnAddNew;
        private ListBox lstResults;
        private Panel dropdownPanel;
        private ToolStripDropDown dropdown;
        private ToolStripControlHost dropdownHost;

        private List<object> items;
        private object selectedItem;

        private string displayMember;
        private string valueMember;
        private string addNewText;

        private bool allowAddNew;
        private bool isOpening;

        private Color borderColor = Color.FromArgb(210, 220, 232);
        private Color activeColor = Color.FromArgb(23, 105, 210);
        private Color backgroundColor = Color.White;
        private Color textColor = Color.FromArgb(40, 50, 65);

        public SearchableComboBox()
        {
            items = new List<object>();

            displayMember = "";
            valueMember = "";
            addNewText = "+ Agregar nuevo registro";

            allowAddNew = true;
            isOpening = false;

            InitializeComponent();
            InitializeDropdown();
            ConfigureEvents();

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            BackColor = backgroundColor;
            ForeColor = textColor;
            Size = new Size(300, 42);
            MinimumSize = new Size(150, 42);
            Font = new Font("Segoe UI", 10F);

            UpdateLayoutControls();
        }

        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            btnDropdown = new Button();

            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = textColor;
            txtSearch.BackColor = backgroundColor;
            txtSearch.Location = new Point(12, 11);
            txtSearch.Width = 230;
            txtSearch.Height = 22;
            txtSearch.TabIndex = 0;

            btnDropdown.Text = "▼";
            btnDropdown.Font = new Font("Segoe UI", 8F);
            btnDropdown.ForeColor = activeColor;
            btnDropdown.BackColor = backgroundColor;
            btnDropdown.FlatStyle = FlatStyle.Flat;
            btnDropdown.FlatAppearance.BorderSize = 0;
            btnDropdown.Cursor = Cursors.Hand;
            btnDropdown.Size = new Size(35, 38);
            btnDropdown.TabIndex = 1;

            Controls.Add(txtSearch);
            Controls.Add(btnDropdown);
        }

        private void InitializeDropdown()
        {
            dropdownPanel = new Panel();

            dropdownPanel.BackColor = backgroundColor;
            dropdownPanel.Size = new Size(300, 240);
            dropdownPanel.Padding = new Padding(5);

            btnAddNew = new Button();

            btnAddNew.Text = addNewText;
            btnAddNew.Dock = DockStyle.Top;
            btnAddNew.Height = 40;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.FlatAppearance.BorderSize = 0;
            btnAddNew.BackColor = Color.FromArgb(235, 243, 255);
            btnAddNew.ForeColor = activeColor;
            btnAddNew.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddNew.Cursor = Cursors.Hand;

            lstResults = new ListBox();

            lstResults.Dock = DockStyle.Fill;
            lstResults.BorderStyle = BorderStyle.None;
            lstResults.BackColor = Color.White;
            lstResults.ForeColor = textColor;
            lstResults.Font = new Font("Segoe UI", 10F);
            lstResults.IntegralHeight = false;
            lstResults.ItemHeight = 34;
            lstResults.DrawMode = DrawMode.OwnerDrawFixed;

            dropdownPanel.Controls.Add(lstResults);
            dropdownPanel.Controls.Add(btnAddNew);

            dropdown = new ToolStripDropDown();

            dropdown.AutoSize = false;
            dropdown.AutoClose = false;
            dropdown.Padding = Padding.Empty;
            dropdown.Margin = Padding.Empty;
            dropdown.BackColor = Color.White;

            dropdownHost = new ToolStripControlHost(dropdownPanel);

            dropdownHost.AutoSize = false;
            dropdownHost.Padding = Padding.Empty;
            dropdownHost.Margin = Padding.Empty;
            dropdownHost.Size = dropdownPanel.Size;

            dropdown.Items.Add(dropdownHost);

            dropdownPanel.Paint += DropdownPanel_Paint;
        }

        private void ConfigureEvents()
        {
            txtSearch.TextChanged += TxtSearch_TextChanged;

            txtSearch.Enter += TxtSearch_Enter;

            btnDropdown.Click += BtnDropdown_Click;

            btnAddNew.Click += BtnAddNew_Click;

            lstResults.MouseClick += LstResults_MouseClick;

            lstResults.KeyDown += LstResults_KeyDown;

            lstResults.DrawItem += LstResults_DrawItem;

            dropdown.Closed += Dropdown_Closed;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            selectedItem = null;

            FilterItems();

            if (!dropdown.Visible && txtSearch.Focused)
            {
                OpenDropdown();
            }
        }

        private void TxtSearch_Enter(object sender, EventArgs e)
        {
            if (selectedItem != null)
            {
                txtSearch.SelectAll();
            }

            OpenDropdown();
        }

        private void BtnDropdown_Click(object sender, EventArgs e)
        {
            if (dropdown.Visible)
            {
                dropdown.Close();
            }
            else
            {
                OpenDropdown();
                txtSearch.Focus();
            }
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            dropdown.Close();

            if (AddNewRequested != null)
            {
                AddNewRequested(this, EventArgs.Empty);
            }
        }

        private void LstResults_MouseClick(object sender, MouseEventArgs e)
        {
            int index = lstResults.IndexFromPoint(e.Location);

            if (index >= 0)
            {
                lstResults.SelectedIndex = index;
                SelectCurrentItem();
            }
        }

        private void LstResults_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectCurrentItem();
                e.Handled = true;
            }
        }

        private void Dropdown_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            isOpening = false;
        }
        public void OpenDropdown()
        {
            if (dropdown.Visible || isOpening)
                return;

            isOpening = true;

            FilterItems();

            UpdateDropdownSize();

            dropdown.Show(this, new Point(0, Height));

            // Devolver el foco al buscador
            txtSearch.Focus();

            txtSearch.SelectionStart = txtSearch.Text.Length;

            isOpening = false;
        }
        public void CloseDropdown()
        {
            if (dropdown.Visible)
            {
                dropdown.Close();
            }
        }
        private void UpdateDropdownSize()
        {
            int dropdownHeight = 240;

            dropdownPanel.Size = new Size(Width, dropdownHeight);

            dropdown.Size = new Size(Width, dropdownHeight);

            dropdownHost.Size = new Size(Width, dropdownHeight);
        }

        private void FilterItems()
        {
            if (lstResults == null || txtSearch == null)
                return;

            string search = txtSearch.Text.Trim();

            List<object> filtered = items
                .Where(delegate (object item)
                {
                    string name = GetDisplayValue(item);

                    return name.IndexOf(
                        search,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0;
                })
                .ToList();

            lstResults.BeginUpdate();

            try
            {
                lstResults.DataSource = null;
                lstResults.Items.Clear();

                lstResults.DisplayMember = displayMember;

                foreach (object item in filtered)
                {
                    lstResults.Items.Add(item);
                }
            }
            finally
            {
                lstResults.EndUpdate();
            }

            lstResults.SelectedIndex = -1;
            lstResults.Invalidate();
        }

        private string GetDisplayValue(object item)
        {
            if (item == null)
            {
                return "";
            }

            if (string.IsNullOrWhiteSpace(displayMember))
            {
                return item.ToString();
            }

            PropertyInfo property = item.GetType().GetProperty(displayMember);

            if (property == null)
            {
                return item.ToString();
            }

            object value = property.GetValue(item, null);

            if (value == null)
            {
                return "";
            }

            return value.ToString();
        }

        private object GetPropertyValue(object item, string propertyName)
        {
            if (item == null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return item;
            }

            PropertyInfo property = item.GetType().GetProperty(propertyName);

            if (property == null)
            {
                return null;
            }

            return property.GetValue(item, null);
        }

        // ==========================================
        // SELECCIONAR REGISTRO
        // ==========================================

        private void SelectCurrentItem()
        {
            if (lstResults.SelectedItem == null)
            {
                return;
            }

            selectedItem = lstResults.SelectedItem;

            txtSearch.Text = GetDisplayValue(selectedItem);

            CloseDropdown();

            if (SelectedValueChanged != null)
            {
                SelectedValueChanged(this, EventArgs.Empty);
            }
        }

        // ==========================================
        // LIMPIAR SELECCIÓN
        // ==========================================

        public void ClearSelection()
        {
            selectedItem = null;

            txtSearch.Clear();

            lstResults.SelectedIndex = -1;

            CloseDropdown();

            if (SelectedValueChanged != null)
            {
                SelectedValueChanged(this, EventArgs.Empty);
            }
        }

        // ==========================================
        // DIBUJAR ELEMENTOS DE LA LISTA
        // ==========================================

        private void LstResults_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            e.DrawBackground();

            bool selected = (e.State & DrawItemState.Selected) ==
                            DrawItemState.Selected;

            Color itemColor = selected
                ? Color.FromArgb(235, 243, 255)
                : Color.White;

            using (SolidBrush brush = new SolidBrush(itemColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            string text = lstResults.GetItemText(
                lstResults.Items[e.Index]
            );

            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(
                    text,
                    Font,
                    textBrush,
                    e.Bounds.Left + 12,
                    e.Bounds.Top + 8
                );
            }

            e.DrawFocusRectangle();
        }

        // ==========================================
        // BORDES DEL DESPLEGABLE
        // ==========================================

        private void DropdownPanel_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    dropdownPanel.Width - 1,
                    dropdownPanel.Height - 1
                );
            }
        }

        private void UpdateLayoutControls()
        {
            if (txtSearch == null || btnDropdown == null)
            {
                return;
            }

            txtSearch.Location = new Point(12, 11);
            txtSearch.Width = Width - 60;

            btnDropdown.Location = new Point(Width - 40, 2);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            UpdateLayoutControls();

            if (dropdownPanel != null)
            {
                UpdateDropdownSize();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Color currentBorder = txtSearch.Focused
                ? activeColor
                : borderColor;

            using (Pen pen = new Pen(currentBorder, 1.5F))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    Width - 1,
                    Height - 1
                );
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IEnumerable DataSource
        {
            get { return items; }

            set
            {
                if (value == null)
                {
                    items = new List<object>();
                }
                else
                {
                    items = value.Cast<object>().ToList();
                }

                FilterItems();
            }
        }

        [Category("Data")]
        [Description("Propiedad que indica el campo que se mostrará.")]
        public string DisplayMember
        {
            get { return displayMember; }

            set
            {
                displayMember = value;
                FilterItems();
            }
        }

        [Category("Data")]
        [Description("Propiedad que indica el identificador del registro.")]
        public string ValueMember
        {
            get { return valueMember; }

            set { valueMember = value; }
        }

        [Category("Behavior")]
        [DefaultValue(true)]
        public bool AllowAddNew
        {
            get { return allowAddNew; }

            set
            {
                allowAddNew = value;

                if (btnAddNew != null)
                {
                    btnAddNew.Visible = value;
                }
            }
        }

        [Category("Behavior")]
        public string AddNewText
        {
            get { return addNewText; }

            set
            {
                addNewText = value;

                if (btnAddNew != null)
                {
                    btnAddNew.Text = value;
                }
            }
        }

        [Browsable(false)]
        public object SelectedItem
        {
            get { return selectedItem; }
        }

        [Browsable(false)]
        public object SelectedValue
        {
            get
            {
                return GetPropertyValue(selectedItem, valueMember);
            }
        }

        [Browsable(false)]
        public string SearchText
        {
            get { return txtSearch.Text; }
            set { txtSearch.Text = value; }
        }

        // ==========================================
        // EVENTOS PUBLICOS
        // ==========================================

        public event EventHandler SelectedValueChanged;

        public event EventHandler AddNewRequested;
    }
}
