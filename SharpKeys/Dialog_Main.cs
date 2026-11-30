using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections;
using System.Windows.Forms;
using System.ComponentModel;
using System.IO;
using Microsoft.Win32;
using System.Runtime.CompilerServices;

namespace SharpKeys
{
    /// <summary>
    /// Summary description for Dialog_Main.
    /// </summary>
    public class Dialog_Main : System.Windows.Forms.Form
    {
        // Field for saving window position
        private Rectangle m_rcWindow;

        // Field for registy storage
        private string m_strRegKey = "Software\\RandyRants\\SharpKeys";

        // Hashtable for tracking text to scan codes
        private Hashtable m_hashKeys = null;

        // Dirty flag (to see track if mappings have been saved)
        private bool m_bDirty = false;

        private System.Windows.Forms.ListView lvKeys;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.ColumnHeader lvcFrom;
        private System.Windows.Forms.ColumnHeader lvcTo;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel urlMain;
        private System.Windows.Forms.MenuItem menuItem5;
        private System.Windows.Forms.MenuItem mniAdd;
        private System.Windows.Forms.MenuItem mniEdit;
        private System.Windows.Forms.MenuItem mniDelete;
        private System.Windows.Forms.MenuItem mniDeleteAll;
        private System.Windows.Forms.ContextMenu mnuPop;
        private Panel mainPanel;
        private Panel headerPanel;
        private Label displayProduct;
        private LinkLabel urlCode;
        private Button btnLoadKeys;
        private Button btnSaveKeys;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;

        public Dialog_Main()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dialog_Main));
            this.lvKeys = new System.Windows.Forms.ListView();
            this.lvcFrom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvcTo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.mnuPop = new System.Windows.Forms.ContextMenu();
            this.mniAdd = new System.Windows.Forms.MenuItem();
            this.mniEdit = new System.Windows.Forms.MenuItem();
            this.mniDelete = new System.Windows.Forms.MenuItem();
            this.menuItem5 = new System.Windows.Forms.MenuItem();
            this.mniDeleteAll = new System.Windows.Forms.MenuItem();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.urlMain = new System.Windows.Forms.LinkLabel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.btnLoadKeys = new System.Windows.Forms.Button();
            this.btnSaveKeys = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.displayProduct = new System.Windows.Forms.Label();
            this.urlCode = new System.Windows.Forms.LinkLabel();
            this.mainPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvKeys
            // 
            this.lvKeys.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvKeys.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvcFrom,
            this.lvcTo});
            this.lvKeys.ContextMenu = this.mnuPop;
            this.lvKeys.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lvKeys.FullRowSelect = true;
            this.lvKeys.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvKeys.HideSelection = false;
            this.lvKeys.Location = new System.Drawing.Point(26, 82);
            this.lvKeys.Margin = new System.Windows.Forms.Padding(6);
            this.lvKeys.MultiSelect = false;
            this.lvKeys.Name = "lvKeys";
            this.lvKeys.Size = new System.Drawing.Size(1059, 476);
            this.lvKeys.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvKeys.TabIndex = 0;
            this.lvKeys.UseCompatibleStateImageBehavior = false;
            this.lvKeys.View = System.Windows.Forms.View.Details;
            this.lvKeys.SelectedIndexChanged += new System.EventHandler(this.lvKeys_SelectedIndexChanged);
            this.lvKeys.DoubleClick += new System.EventHandler(this.lvKeys_DoubleClick);
            // 
            // lvcFrom
            // 
            this.lvcFrom.Text = "映射此键:";
            // 
            // lvcTo
            // 
            this.lvcTo.Text = "到此键:";
            // 
            // mnuPop
            // 
            this.mnuPop.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.mniAdd,
            this.mniEdit,
            this.mniDelete,
            this.menuItem5,
            this.mniDeleteAll});
            this.mnuPop.Popup += new System.EventHandler(this.mnuPop_Popup);
            // 
            // mniAdd
            // 
            this.mniAdd.Index = 0;
            this.mniAdd.Text = "添加";
            this.mniAdd.Click += new System.EventHandler(this.mniAdd_Click);
            // 
            // mniEdit
            // 
            this.mniEdit.Index = 1;
            this.mniEdit.Text = "编辑";
            this.mniEdit.Click += new System.EventHandler(this.mniEdit_Click);
            // 
            // mniDelete
            // 
            this.mniDelete.Index = 2;
            this.mniDelete.Text = "删除";
            this.mniDelete.Click += new System.EventHandler(this.mniDelete_Click);
            // 
            // menuItem5
            // 
            this.menuItem5.Index = 3;
            this.menuItem5.Text = "-";
            // 
            // mniDeleteAll
            // 
            this.mniDeleteAll.Index = 4;
            this.mniDeleteAll.Text = "清空列表";
            this.mniDeleteAll.Click += new System.EventHandler(this.mniDeleteAll_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.SystemColors.Control;
            this.btnSave.Location = new System.Drawing.Point(749, 572);
            this.btnSave.Margin = new System.Windows.Forms.Padding(6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(194, 42);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "写入注册表(&W)";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.Location = new System.Drawing.Point(954, 572);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(132, 42);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "关闭(&C)";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.BackColor = System.Drawing.SystemColors.Control;
            this.btnAdd.Location = new System.Drawing.Point(25, 573);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(6);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(132, 42);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "添加(&A)";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.BackColor = System.Drawing.SystemColors.Control;
            this.btnDelete.Location = new System.Drawing.Point(311, 572);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(6);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(132, 42);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "删除(&D)";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEdit.BackColor = System.Drawing.SystemColors.Control;
            this.btnEdit.Location = new System.Drawing.Point(168, 573);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(6);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(132, 42);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "编辑(&E)";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDeleteAll.BackColor = System.Drawing.SystemColors.Control;
            this.btnDeleteAll.Location = new System.Drawing.Point(454, 572);
            this.btnDeleteAll.Margin = new System.Windows.Forms.Padding(6);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(132, 42);
            this.btnDeleteAll.TabIndex = 4;
            this.btnDeleteAll.Text = "清空(&L)";
            this.btnDeleteAll.UseVisualStyleBackColor = false;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label11.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label11.Location = new System.Drawing.Point(16, 688);
            this.label11.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(1078, 6);
            this.label11.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label1.Location = new System.Drawing.Point(28, 711);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(522, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "SharpKeys 3.9.4 - Copyright 2004 - 2022 RandyRants.com";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label2.Location = new System.Drawing.Point(28, 744);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(412, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "用于在 Windows 下重映射按键的注册表工具";
            // 
            // urlMain
            // 
            this.urlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.urlMain.AutoSize = true;
            this.urlMain.BackColor = System.Drawing.Color.Transparent;
            this.urlMain.LinkColor = System.Drawing.SystemColors.HotTrack;
            this.urlMain.Location = new System.Drawing.Point(826, 744);
            this.urlMain.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.urlMain.Name = "urlMain";
            this.urlMain.Size = new System.Drawing.Size(249, 25);
            this.urlMain.TabIndex = 12;
            this.urlMain.TabStop = true;
            this.urlMain.Text = "http://www.randyrants.com/";
            this.urlMain.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.urlMain.VisitedLinkColor = System.Drawing.SystemColors.HotTrack;
            this.urlMain.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.urlMain_LinkClicked);
            // 
            // mainPanel
            // 
            this.mainPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainPanel.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.mainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainPanel.Controls.Add(this.btnLoadKeys);
            this.mainPanel.Controls.Add(this.btnSaveKeys);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Controls.Add(this.urlCode);
            this.mainPanel.Controls.Add(this.urlMain);
            this.mainPanel.Controls.Add(this.label2);
            this.mainPanel.Controls.Add(this.lvKeys);
            this.mainPanel.Controls.Add(this.btnAdd);
            this.mainPanel.Controls.Add(this.label1);
            this.mainPanel.Controls.Add(this.btnEdit);
            this.mainPanel.Controls.Add(this.btnDelete);
            this.mainPanel.Controls.Add(this.label11);
            this.mainPanel.Controls.Add(this.btnDeleteAll);
            this.mainPanel.Controls.Add(this.btnSave);
            this.mainPanel.Controls.Add(this.btnClose);
            this.mainPanel.Location = new System.Drawing.Point(22, 22);
            this.mainPanel.Margin = new System.Windows.Forms.Padding(6);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1113, 792);
            this.mainPanel.TabIndex = 12;
            this.mainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainPanel_Paint);
            // 
            // btnLoadKeys
            // 
            this.btnLoadKeys.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadKeys.BackColor = System.Drawing.SystemColors.Control;
            this.btnLoadKeys.Location = new System.Drawing.Point(25, 627);
            this.btnLoadKeys.Margin = new System.Windows.Forms.Padding(6);
            this.btnLoadKeys.Name = "btnLoadKeys";
            this.btnLoadKeys.Size = new System.Drawing.Size(132, 42);
            this.btnLoadKeys.TabIndex = 7;
            this.btnLoadKeys.Text = "加载(&O)";
            this.btnLoadKeys.UseVisualStyleBackColor = false;
            this.btnLoadKeys.Click += new System.EventHandler(this.btnLoadKeys_Click);
            // 
            // btnSaveKeys
            // 
            this.btnSaveKeys.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveKeys.BackColor = System.Drawing.SystemColors.Control;
            this.btnSaveKeys.Location = new System.Drawing.Point(168, 627);
            this.btnSaveKeys.Margin = new System.Windows.Forms.Padding(6);
            this.btnSaveKeys.Name = "btnSaveKeys";
            this.btnSaveKeys.Size = new System.Drawing.Size(132, 42);
            this.btnSaveKeys.TabIndex = 8;
            this.btnSaveKeys.Text = "保存(&S)";
            this.btnSaveKeys.UseVisualStyleBackColor = false;
            this.btnSaveKeys.Click += new System.EventHandler(this.btnSaveKeys_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.headerPanel.BackColor = System.Drawing.Color.Transparent;
            this.headerPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.headerPanel.Controls.Add(this.displayProduct);
            this.headerPanel.Location = new System.Drawing.Point(-2, -1);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(6);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1114, 54);
            this.headerPanel.TabIndex = 7;
            this.headerPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.headerPanel_Paint);
            // 
            // displayProduct
            // 
            this.displayProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.displayProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.displayProduct.ForeColor = System.Drawing.SystemColors.WindowText;
            this.displayProduct.Location = new System.Drawing.Point(18, 3);
            this.displayProduct.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.displayProduct.Name = "displayProduct";
            this.displayProduct.Size = new System.Drawing.Size(1075, 42);
            this.displayProduct.TabIndex = 1;
            this.displayProduct.Text = "SharpKeys";
            this.displayProduct.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // urlCode
            // 
            this.urlCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.urlCode.AutoSize = true;
            this.urlCode.BackColor = System.Drawing.Color.Transparent;
            this.urlCode.LinkColor = System.Drawing.SystemColors.HotTrack;
            this.urlCode.Location = new System.Drawing.Point(708, 711);
            this.urlCode.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.urlCode.Name = "urlCode";
            this.urlCode.Size = new System.Drawing.Size(367, 25);
            this.urlCode.TabIndex = 11;
            this.urlCode.TabStop = true;
            this.urlCode.Text = "https://github.com/randyrants/sharpkeys/";
            this.urlCode.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.urlCode.VisitedLinkColor = System.Drawing.SystemColors.HotTrack;
            this.urlCode.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.urlMain_LinkClicked);
            // 
            // Dialog_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1159, 838);
            this.Controls.Add(this.mainPanel);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MinimumSize = new System.Drawing.Size(1156, 838);
            this.Name = "Dialog_Main";
            this.Text = "SharpKeys";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Dialog_Main_Closing);
            this.Load += new System.EventHandler(this.Dialog_Main_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Dialog_Main_Paint);
            this.Resize += new System.EventHandler(this.Dialog_Main_Resize);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Dialog_Main());
        }

        private void LoadRegistrySettings()
        {
            // First load the window positions from registry
            RegistryKey regKey = Registry.CurrentUser.OpenSubKey(m_strRegKey);
            Rectangle rc = new Rectangle(10, 10, 750, 550);
            int nWinState = 0, nWarning = 0;

            if (regKey != null)
            {
                // Load Window Pos
                nWinState = (int)regKey.GetValue("MainWinState", 0);
                rc.X = (int)regKey.GetValue("MainX", 10);
                rc.Y = (int)regKey.GetValue("MainY", 10);
                rc.Width = (int)regKey.GetValue("MainCX", 750);
                rc.Height = (int)regKey.GetValue("MainCY", 550);

                nWarning = (int)regKey.GetValue("ShowWarning", 0);
                regKey.Close();
            }

            if (nWarning == 0)
            {
                MessageBox.Show("欢迎使用 SharpKeys！\n\n本程序将在注册表中添加一个项，用于更改键盘上某些按键的功能。\n\n此功能需要 Windows 2000 至 Windows 11，使用 SharpKeys 的风险由您自行承担！\n\n祝您使用愉快！\nRandyRants.com", "SharpKeys");
            }

            // Set the WinPos
            m_rcWindow = rc;
            DesktopBounds = m_rcWindow;
            WindowState = (FormWindowState)nWinState;

            // now load the scan code map
            RegistryKey regScanMapKey = Registry.LocalMachine.OpenSubKey("System\\CurrentControlSet\\Control\\Keyboard Layout");
            if (regScanMapKey != null)
            {
                byte[] bytes = (byte[])regScanMapKey.GetValue("Scancode Map");
                if (bytes == null)
                {
                    regScanMapKey.Close();
                    return;
                }

                LoadListWithKeys(bytes);

                regScanMapKey.Close();
            }
        }

        private void LoadListWithKeys(byte[] bytes)
        {
            // can skip the first 8 bytes as they are ALWAYS 0x00
            // the 9th byte is ALWAYS the total number of mappings (including the trailing null pointer)
            if (bytes.Length > 8)
            {
                int nTotal = Int32.Parse(bytes[8].ToString());
                for (int i = 0; i < nTotal - 1; i++)
                {
                    // scan codes are stored in ToHi ToLo FromHi FromLo
                    String strFrom, strFromCode, strTo, strToCode;
                    strFromCode = string.Format("{0,2:X}_{1,2:X}", bytes[(i * 4) + 12 + 3], bytes[(i * 4) + 12 + 2]);
                    strFromCode = strFromCode.Replace(" ", "0");
                    strFrom = string.Format("{0} ({1})", (string)m_hashKeys[strFromCode], strFromCode);

                    strToCode = string.Format("{0,2:X}_{1,2:X}", bytes[(i * 4) + 12 + 1], bytes[(i * 4) + 12 + 0]);
                    strToCode = strToCode.Replace(" ", "0");
                    strTo = string.Format("{0} ({1})", (string)m_hashKeys[strToCode], strToCode);

                    ListViewItem lvI = lvKeys.Items.Add(strFrom);
                    lvI.SubItems.Add(strTo);
                }
            }
        }

        private void SaveRegistrySettings()
        {
            // Only save the window position info on close; user is prompted to save mappings elsewhere
            RegistryKey regKey = Registry.CurrentUser.CreateSubKey(m_strRegKey);

            // Save Window Pos
            regKey.SetValue("MainWinState", (int)WindowState);
            regKey.SetValue("MainX", m_rcWindow.X);
            regKey.SetValue("MainY", m_rcWindow.Y);
            regKey.SetValue("MainCX", m_rcWindow.Width);
            regKey.SetValue("MainCY", m_rcWindow.Height);
            regKey.SetValue("ShowWarning", 1);
        }

        private void SaveMappingsToRegistry()
        {
            Cursor = Cursors.WaitCursor;

            // Open the key to save the scancodes
            RegistryKey regScanMapKey = Registry.LocalMachine.CreateSubKey("System\\CurrentControlSet\\Control\\Keyboard Layout");
            if (regScanMapKey != null)
            {
                if (lvKeys.Items.Count <= 0)
                {
                    // the second param is required; this will throw an exception if the value isn't found,
                    // and it might not always be there (which is valid), so it's ok to ignore it
                    regScanMapKey.DeleteValue("Scancode Map", false);
                }
                else
                {
                    byte[] bytes = DefineScancodeMap();

                    // dump to the registry
                    regScanMapKey.SetValue("Scancode Map", bytes);
                }
                regScanMapKey.Close();
            }
            m_bDirty = false;
            Cursor = Cursors.Default;

            MessageBox.Show("按键映射已成功写入注册表。\n\n请注销或重新启动计算机以使更改生效！", "SharpKeys");
        }

        private byte[] DefineScancodeMap()
        {
            int nCount = lvKeys.Items.Count;

            // create a new byte array that is:
            //   8 bytes that are always 00 00 00 00 00 00 00 00 (as is required)
            // + 4 bytes that are used for the count nn 00 00 00 (as is required)
            // + 4 bytes per mapping
            // + 4 bytes for the last mapping (required)
            byte[] bytes = new byte[8 + 4 + (4 * nCount) + 4];

            // skip first 8 (0-7)

            // set 8 to the count, plus the trailing null
            bytes[8] = Convert.ToByte(nCount + 1);

            // skip 9, 10, 11

            // add up the list
            for (int i = 0; i < nCount; i++)
            {
                String str = lvKeys.Items[i].SubItems[1].Text; //Example: (E0_0020)
                int BinaryStartIndex = str.LastIndexOf("_") + 1;
                int BinaryLength = str.LastIndexOf(")") - str.LastIndexOf("_") - 1;
                String Binary = str.Substring(BinaryStartIndex, BinaryLength); //Example: 0020
                String Reg = str.Substring(str.LastIndexOf("(") + 1, 2); //Example: E0
                if (Binary.Length > 2)
                {
                    Binary = Binary.Substring(2);
                }

                bytes[(i * 4) + 12 + 0] = Convert.ToByte(Binary, 16);
                bytes[(i * 4) + 12 + 1] = Convert.ToByte(Reg, 16);

                str = lvKeys.Items[i].Text; //Example: (E0_0020)
                BinaryStartIndex = str.LastIndexOf("_") + 1;
                BinaryLength = str.LastIndexOf(")") - str.LastIndexOf("_") - 1;
                Binary = str.Substring(BinaryStartIndex, BinaryLength); //Example: 0020
                Reg = str.Substring(str.LastIndexOf("(") + 1, 2); //Example: E0
                if (Binary.Length > 2)
                {
                    Binary = Binary.Substring(2);
                }

                bytes[(i * 4) + 12 + 2] = Convert.ToByte(Binary, 16);
                bytes[(i * 4) + 12 + 3] = Convert.ToByte(Reg, 16);
            }

            // last 4 are 0's

            return bytes;
        }

        /// <summary>
        /// Finds the index of the ListBox entry whose scan-code suffix matches (e.g. "(00_00)").
        /// Entries are formatted as "&lt;display name&gt; (&lt;code&gt;)"; matching on the suffix keeps the
        /// lookup independent of the display language.
        /// </summary>
        private int FindItemByScanCode(ListBox box, string strCode)
        {
            string strSuffix = "(" + strCode + ")";
            for (int i = 0; i < box.Items.Count; i++)
            {
                if (box.Items[i].ToString().EndsWith(strSuffix))
                    return i;
            }
            return -1;
        }

        private void AddMapping()
        {
            // max out the mapping at 104
            if (lvKeys.Items.Count >= 104)
            {
                MessageBox.Show("SharpKeys 支持的映射数量上限为 16 条。\n\n请先删除一条已有映射，再添加新映射！", "SharpKeys");
                return;
            }

            // adding a new mapping, so prep the add dialog with all of the scancodes
            Dialog_KeyItem dlg = new Dialog_KeyItem();
            dlg.m_hashKeys = m_hashKeys; // passed into this dialog so it can go out to the next
            IDictionaryEnumerator iDic = m_hashKeys.GetEnumerator();
            while (iDic.MoveNext() == true)
            {
                string str = string.Format("{0} ({1})", iDic.Value, iDic.Key);
                dlg.lbFrom.Items.Add(str);
                dlg.lbTo.Items.Add(str);
            }

            // remove the null setting for "From" since you can never have a null key to map
            int nPos = FindItemByScanCode(dlg.lbFrom, "00_00");
            if (nPos > -1)
                dlg.lbFrom.Items.RemoveAt(nPos);

            // Now remove any of the keys that have already been mapped in the list (can't double up on from's)
            for (int i = 0; i < lvKeys.Items.Count; i++)
            {
                nPos = dlg.lbFrom.FindString(lvKeys.Items[i].Text);
                if (nPos > -1)
                    dlg.lbFrom.Items.RemoveAt(nPos);
            }

            // let C# sort the lists
            dlg.lbFrom.Sorted = true;
            dlg.lbTo.Sorted = true;

            // UI stuff
            dlg.Text = "SharpKeys: 添加新按键映射";
            dlg.lbFrom.SelectedIndex = 0;
            dlg.lbTo.SelectedIndex = 0;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                m_bDirty = true;

                // Add the list, as it's past inspection.
                ListViewItem lvI = lvKeys.Items.Add(dlg.lbFrom.Text);
                lvI.SubItems.Add(dlg.lbTo.Text);
                lvI.Selected = true;
            }
            lvKeys.Focus();
        }

        private void EditMapping()
        {
            // make sure something was selecting
            if (lvKeys.SelectedItems.Count <= 0)
            {
                MessageBox.Show("请先选择要编辑的映射！", "SharpKeys");
                return;
            }

            // built the drop down lists no matter what
            Dialog_KeyItem dlg = new Dialog_KeyItem();
            dlg.m_hashKeys = m_hashKeys; // passed into this dialog so it can go out to the next
            IDictionaryEnumerator iDic = m_hashKeys.GetEnumerator();
            while (iDic.MoveNext() == true)
            {
                string str = string.Format("{0} ({1})", iDic.Value, iDic.Key);
                dlg.lbFrom.Items.Add(str);
                dlg.lbTo.Items.Add(str);
            }

            // remove the null setting for "From" since you can never have a null key to map
            int nPos = FindItemByScanCode(dlg.lbFrom, "00_00");
            if (nPos > -1)
                dlg.lbFrom.Items.RemoveAt(nPos);

            // remove any of the existing from key mappings however, leave in the one that has currently
            // been selected!
            for (int i = 0; i < lvKeys.Items.Count; i++)
            {
                nPos = dlg.lbFrom.FindString(lvKeys.Items[i].Text);
                if ((nPos > -1) && (lvKeys.Items[i].Text != lvKeys.SelectedItems[0].Text))
                {
                    dlg.lbFrom.Items.RemoveAt(nPos);
                }
            }

            // Let C# sort the lists
            dlg.lbFrom.Sorted = true;
            dlg.lbTo.Sorted = true;

            // as it's an edit, set the drop down lists to the current From value
            nPos = dlg.lbFrom.FindString(lvKeys.SelectedItems[0].Text);
            if (nPos > -1)
                dlg.lbFrom.SelectedIndex = nPos;
            else
                dlg.lbFrom.SelectedIndex = 0;

            // as it's an edit, set the drop down lists to the current To value
            nPos = dlg.lbTo.FindString(lvKeys.SelectedItems[0].SubItems[1].Text);
            if (nPos > -1)
                dlg.lbTo.SelectedIndex = nPos;
            else
                dlg.lbTo.SelectedIndex = 0;

            dlg.Text = "SharpKeys: 编辑按键映射";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                m_bDirty = true;

                // update the select mapping item in the list view
                lvKeys.SelectedItems[0].Text = dlg.lbFrom.Text;
                lvKeys.SelectedItems[0].SubItems[1].Text = dlg.lbTo.Text;
            }
            lvKeys.Focus();
        }

        private void DeleteMapping()
        {
            // Pop a mapping out of the list view
            if (lvKeys.SelectedItems.Count <= 0)
            {
                MessageBox.Show("请先选择要删除的映射！", "SharpKeys");
                return;
            }

            lvKeys.Items.Remove(lvKeys.SelectedItems[0]);

            m_bDirty = true;
        }

        private void DeleteAllMapping()
        {
            // Since removing all is a big step, get a confirmation
            DialogResult dlgRes = MessageBox.Show("“清空”将清除当前按键映射列表，但在您点击“写入注册表”之前，注册表不会被更新。\n\n确定要清空此按键映射列表吗？", "SharpKeys", MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button2);
            if (dlgRes == DialogResult.No)
            {
                return;
            }

            CleanOutTheList();
        }

        private void CleanOutTheList()
        {
            // ...and then clean out the list
            m_bDirty = true;
            btnEdit.Enabled = true;
            btnDelete.Enabled = false;
            lvKeys.Items.Clear();
        }

        private void btnLoadKeys_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "SharpKeys 按键列表 (*.skl)|*.SKL";
            openFileDialog.Title = "打开 SharpKeys 按键列表";
            openFileDialog.DefaultExt = "skl";
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            openFileDialog.CheckPathExists = true;
            openFileDialog.RestoreDirectory = true;
            openFileDialog.Multiselect = false;
            openFileDialog.ShowHelp = false;
            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string filename = openFileDialog.FileName;
            byte[] bytes = File.ReadAllBytes(filename);

            if (bytes.Length > 0)
            {
                try
                {
                    CleanOutTheList();
                    LoadListWithKeys(bytes);
                    m_bDirty = true;
                }
                catch
                {
                    MessageBox.Show("您尝试加载的文件不是有效的 SKL 文件！", "SharpKeys");
                }
            }
            else
            {
                MessageBox.Show("您尝试打开的文件是空的！", "SharpKeys");
            }
        }

        private void btnSaveKeys_Click(object sender, EventArgs e)
        {
            if (lvKeys.Items.Count <= 0)
            {
                MessageBox.Show("没有可保存到文件的重映射按键！", "SharpKeys");
                return;
            }
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "SharpKeys 按键列表 (*.skl)|*.SKL";
            saveDialog.Title = "保存 SharpKeys 按键列表";
            saveDialog.DefaultExt = "skl";
            saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            saveDialog.CheckPathExists = true;
            saveDialog.RestoreDirectory = true;
            saveDialog.AddExtension = true;
            saveDialog.ShowHelp = false;
            saveDialog.FileName = "我的按键.skl";
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                // Grab the current bytes in the list
                byte[] bytes = DefineScancodeMap();
                string filename = saveDialog.FileName;
                using (FileStream writer = File.Create(filename))
                {
                    writer.Write(bytes, 0, bytes.Length);
                    writer.Close();
                }
            }
            else
            {
                return;
            }
        }

        private void BuildParseTables()
        {
            if (m_hashKeys != null)
                return;

            // the hash table uses a string in the form of Hi_Lo scan code (in Hex values) 
            // that most sources say are scan codes.  The 00_00 will disable a key - everything else 
            // is pretty obvious.  Display names are localized; lookups against the list boxes are
            // done by scan-code suffix (FindItemByScanCode), so the names can be freely changed here.
            m_hashKeys = new Hashtable();
            m_hashKeys.Add("00_00", "-- 禁用此键");
            m_hashKeys.Add("00_01", "特殊键: Esc");
            m_hashKeys.Add("00_02", "按键: 1 !");
            m_hashKeys.Add("00_03", "按键: 2 @");
            m_hashKeys.Add("00_04", "按键: 3 #");
            m_hashKeys.Add("00_05", "按键: 4 $");
            m_hashKeys.Add("00_06", "按键: 5 %");
            m_hashKeys.Add("00_07", "按键: 6 ^");
            m_hashKeys.Add("00_08", "按键: 7 &");
            m_hashKeys.Add("00_09", "按键: 8 *");
            m_hashKeys.Add("00_0A", "按键: 9 (");
            m_hashKeys.Add("00_0B", "按键: 0 )");
            m_hashKeys.Add("00_0C", "按键: - _");
            m_hashKeys.Add("00_0D", "按键: = +");
            m_hashKeys.Add("00_0E", "特殊键: Backspace");
            m_hashKeys.Add("00_0F", "特殊键: Tab");

            m_hashKeys.Add("00_10", "按键: Q");
            m_hashKeys.Add("00_11", "按键: W");
            m_hashKeys.Add("00_12", "按键: E");
            m_hashKeys.Add("00_13", "按键: R");
            m_hashKeys.Add("00_14", "按键: T");
            m_hashKeys.Add("00_15", "按键: Y");
            m_hashKeys.Add("00_16", "按键: U");
            m_hashKeys.Add("00_17", "按键: I");
            m_hashKeys.Add("00_18", "按键: O");
            m_hashKeys.Add("00_19", "按键: P");
            m_hashKeys.Add("00_1A", "按键: [ {");
            m_hashKeys.Add("00_1B", "按键: ] }");
            m_hashKeys.Add("00_1C", "特殊键: Enter");
            m_hashKeys.Add("00_1D", "特殊键: 左 Ctrl");
            m_hashKeys.Add("00_1E", "按键: A");
            m_hashKeys.Add("00_1F", "按键: S");

            m_hashKeys.Add("00_20", "按键: D");
            m_hashKeys.Add("00_21", "按键: F");
            m_hashKeys.Add("00_22", "按键: G");
            m_hashKeys.Add("00_23", "按键: H");
            m_hashKeys.Add("00_24", "按键: J");
            m_hashKeys.Add("00_25", "按键: K");
            m_hashKeys.Add("00_26", "按键: L");
            m_hashKeys.Add("00_27", "按键: ; :");
            m_hashKeys.Add("00_28", "按键: ' \"");
            m_hashKeys.Add("00_29", "按键: ` ~");
            m_hashKeys.Add("00_2A", "特殊键: 左 Shift");
            m_hashKeys.Add("00_2B", "按键: \\ |");
            m_hashKeys.Add("00_2C", "按键: Z");
            m_hashKeys.Add("00_2D", "按键: X");
            m_hashKeys.Add("00_2E", "按键: C");
            m_hashKeys.Add("00_2F", "按键: V");

            m_hashKeys.Add("00_30", "按键: B");
            m_hashKeys.Add("00_31", "按键: N");
            m_hashKeys.Add("00_32", "按键: M");
            m_hashKeys.Add("00_33", "按键: , <");
            m_hashKeys.Add("00_34", "按键: . >");
            m_hashKeys.Add("00_35", "按键: / ?");
            m_hashKeys.Add("00_36", "特殊键: 右 Shift");
            m_hashKeys.Add("00_37", "数字键: *");
            m_hashKeys.Add("00_38", "特殊键: 左 Alt");
            m_hashKeys.Add("00_39", "特殊键: Space");
            m_hashKeys.Add("00_3A", "特殊键: Caps Lock");
            m_hashKeys.Add("00_3B", "功能键: F1");
            m_hashKeys.Add("00_3C", "功能键: F2");
            m_hashKeys.Add("00_3D", "功能键: F3");
            m_hashKeys.Add("00_3E", "功能键: F4");
            m_hashKeys.Add("00_3F", "功能键: F5");

            m_hashKeys.Add("00_40", "功能键: F6");
            m_hashKeys.Add("00_41", "功能键: F7");
            m_hashKeys.Add("00_42", "功能键: F8");
            m_hashKeys.Add("00_43", "功能键: F9");
            m_hashKeys.Add("00_44", "功能键: F10");
            m_hashKeys.Add("00_45", "特殊键: Num Lock");
            m_hashKeys.Add("00_46", "特殊键: Scroll Lock");
            m_hashKeys.Add("00_47", "数字键: 7");
            m_hashKeys.Add("00_48", "数字键: 8");
            m_hashKeys.Add("00_49", "数字键: 9");
            m_hashKeys.Add("00_4A", "数字键: -");
            m_hashKeys.Add("00_4B", "数字键: 4");
            m_hashKeys.Add("00_4C", "数字键: 5");
            m_hashKeys.Add("00_4D", "数字键: 6");
            m_hashKeys.Add("00_4E", "数字键: +");
            m_hashKeys.Add("00_4F", "数字键: 1");

            m_hashKeys.Add("00_50", "数字键: 2");
            m_hashKeys.Add("00_51", "数字键: 3");
            m_hashKeys.Add("00_52", "数字键: 0");
            m_hashKeys.Add("00_53", "数字键: .");
            m_hashKeys.Add("00_54", "未知: 0x0054");
            m_hashKeys.Add("00_55", "未知: 0x0055");
            m_hashKeys.Add("00_56", "特殊键: ISO 额外键");
            m_hashKeys.Add("00_57", "功能键: F11");
            m_hashKeys.Add("00_58", "功能键: F12");
            m_hashKeys.Add("00_59", "未知: 0x0059");
            m_hashKeys.Add("00_5A", "未知: 0x005A");
            m_hashKeys.Add("00_5B", "未知: 0x005B");
            m_hashKeys.Add("00_5C", "未知: 0x005C");
            m_hashKeys.Add("00_5D", "未知: 0x005D");
            m_hashKeys.Add("00_5E", "未知: 0x005E");
            m_hashKeys.Add("00_5F", "未知: 0x005F");

            m_hashKeys.Add("00_60", "未知: 0x0060");
            m_hashKeys.Add("00_61", "未知: 0x0061");
            m_hashKeys.Add("00_62", "未知: 0x0062");
            m_hashKeys.Add("00_63", "未知: 0x0063");
            m_hashKeys.Add("00_64", "功能键: F13");
            m_hashKeys.Add("00_65", "功能键: F14");
            m_hashKeys.Add("00_66", "功能键: F15");
            m_hashKeys.Add("00_67", "功能键: F16");   // Mac keyboard 
            m_hashKeys.Add("00_68", "功能键: F17");   // Mac keyboard
            m_hashKeys.Add("00_69", "功能键: F18");   // Mac keyboard
            m_hashKeys.Add("00_6A", "功能键: F19");   // Mac keyboard
            m_hashKeys.Add("00_6B", "功能键: F20");   // IBM Model F 122-keys
            m_hashKeys.Add("00_6C", "功能键: F21");   // IBM Model F 122-keys
            m_hashKeys.Add("00_6D", "功能键: F22");   // IBM Model F 122-keys
            m_hashKeys.Add("00_6E", "功能键: F23");   // IBM Model F 122-keys
            m_hashKeys.Add("00_6F", "功能键: F24");   // IBM Model F 122-keys

            m_hashKeys.Add("00_70", "未知: 0x0070");
            m_hashKeys.Add("00_71", "未知: 0x0071");
            m_hashKeys.Add("00_72", "未知: 0x0072");
            m_hashKeys.Add("00_73", "未知: 0x0073");
            m_hashKeys.Add("00_74", "未知: 0x0074");
            m_hashKeys.Add("00_75", "未知: 0x0075");
            m_hashKeys.Add("00_76", "未知: 0x0076");
            m_hashKeys.Add("00_77", "未知: 0x0077");
            m_hashKeys.Add("00_78", "未知: 0x0078");
            m_hashKeys.Add("00_79", "特殊键: Henkan（日文转换）");
            m_hashKeys.Add("00_7A", "未知: 0x007A");
            m_hashKeys.Add("00_7B", "特殊键: Muhenkan（日文无转换）");
            m_hashKeys.Add("00_7C", "未知: 0x007C");
            m_hashKeys.Add("00_7D", "特殊键: ? -");
            m_hashKeys.Add("00_7E", "未知: 0x007E");
            m_hashKeys.Add("00_7F", "未知: 0x007F");

            m_hashKeys.Add("E0_01", "未知: 0xE001");
            m_hashKeys.Add("E0_02", "未知: 0xE002");
            m_hashKeys.Add("E0_03", "未知: 0xE003");
            m_hashKeys.Add("E0_04", "未知: 0xE004");
            m_hashKeys.Add("E0_05", "未知: 0xE005");
            m_hashKeys.Add("E0_06", "未知: 0xE006");
            m_hashKeys.Add("E0_07", "F-Lock 键: 恢复");
            m_hashKeys.Add("E0_08", "F-Lock 键: 撤销");
            m_hashKeys.Add("E0_09", "未知: 0xE009");
            m_hashKeys.Add("E0_0A", "未知: 0xE00A");
            m_hashKeys.Add("E0_0B", "未知: 0xE00B");
            m_hashKeys.Add("E0_0C", "未知: 0xE00C");
            m_hashKeys.Add("E0_0D", "未知: 0xE00D");
            m_hashKeys.Add("E0_0E", "未知: 0xE00E");
            m_hashKeys.Add("E0_0F", "未知: 0xE00F");

            m_hashKeys.Add("E0_10", "媒体键: 上一曲");
            m_hashKeys.Add("E0_11", "应用键: Messenger");
            m_hashKeys.Add("E0_12", "罗技键: 网络摄像头");
            m_hashKeys.Add("E0_13", "罗技键: iTouch");
            m_hashKeys.Add("E0_14", "罗技键: 购物");
            m_hashKeys.Add("E0_15", "未知: 0xE015");
            m_hashKeys.Add("E0_16", "未知: 0xE016");
            m_hashKeys.Add("E0_17", "未知: 0xE017");
            m_hashKeys.Add("E0_18", "未知: 0xE018");
            m_hashKeys.Add("E0_19", "媒体键: 下一曲");
            m_hashKeys.Add("E0_1A", "未知: 0xE01A");
            m_hashKeys.Add("E0_1B", "未知: 0xE01B");
            m_hashKeys.Add("E0_1C", "数字键: Enter");
            m_hashKeys.Add("E0_1D", "特殊键: 右 Ctrl");
            m_hashKeys.Add("E0_1E", "未知: 0xE01E");
            m_hashKeys.Add("E0_1F", "未知: 0xE01F");

            m_hashKeys.Add("E0_20", "媒体键: 静音");
            m_hashKeys.Add("E0_21", "应用键: 计算器");
            m_hashKeys.Add("E0_22", "媒体键: 播放/暂停");
            m_hashKeys.Add("E0_23", "F-Lock 键: 拼写检查");
            m_hashKeys.Add("E0_24", "媒体键: 停止");
            m_hashKeys.Add("E0_25", "未知: 0xE025");
            m_hashKeys.Add("E0_26", "未知: 0xE026");
            m_hashKeys.Add("E0_27", "未知: 0xE027");
            m_hashKeys.Add("E0_28", "未知: 0xE028");
            m_hashKeys.Add("E0_29", "未知: 0xE029");
            m_hashKeys.Add("E0_2A", "未知: 0xE02A");
            m_hashKeys.Add("E0_2B", "未知: 0xE02B");
            m_hashKeys.Add("E0_2C", "未知: 0xE02C");
            m_hashKeys.Add("E0_2D", "未知: 0xE02D");
            m_hashKeys.Add("E0_2E", "媒体键: 音量减小");
            m_hashKeys.Add("E0_2F", "未知: 0xE02F");

            m_hashKeys.Add("E0_30", "媒体键: 音量增大");
            m_hashKeys.Add("E0_31", "未知: 0xE031");
            m_hashKeys.Add("E0_32", "网页键: 主页");
            m_hashKeys.Add("E0_33", "未知: 0xE033");
            m_hashKeys.Add("E0_34", "未知: 0xE034");
            m_hashKeys.Add("E0_35", "数字键: /");
            m_hashKeys.Add("E0_36", "未知: 0xE036");
            m_hashKeys.Add("E0_37", "特殊键: PrtSc");
            m_hashKeys.Add("E0_38", "特殊键: 右 Alt");
            m_hashKeys.Add("E0_39", "未知: 0xE039");
            m_hashKeys.Add("E0_3A", "未知: 0xE03A");
            m_hashKeys.Add("E0_3B", "F-Lock 键: 帮助");
            m_hashKeys.Add("E0_3C", "F-Lock 键: Office 主页");
            m_hashKeys.Add("E0_3D", "F-Lock 键: 任务窗格");
            m_hashKeys.Add("E0_3E", "F-Lock 键: 新建");
            m_hashKeys.Add("E0_3F", "F-Lock 键: 打开");

            m_hashKeys.Add("E0_40", "F-Lock 键: 关闭");
            m_hashKeys.Add("E0_41", "F-Lock 键: 答复");
            m_hashKeys.Add("E0_42", "F-Lock 键: 转发");
            m_hashKeys.Add("E0_43", "F-Lock 键: 发送");
            m_hashKeys.Add("E0_44", "未知: 0xE044");
            m_hashKeys.Add("E0_45", "特殊键: ?");
            m_hashKeys.Add("E0_46", "特殊键: Break");
            m_hashKeys.Add("E0_47", "特殊键: Home");
            m_hashKeys.Add("E0_48", "方向键: 上");
            m_hashKeys.Add("E0_49", "特殊键: Page Up");
            m_hashKeys.Add("E0_4A", "未知: 0xE04A");
            m_hashKeys.Add("E0_4B", "方向键: 左");
            m_hashKeys.Add("E0_4C", "未知: 0xE04C");
            m_hashKeys.Add("E0_4D", "方向键: 右");
            m_hashKeys.Add("E0_4E", "未知: 0xE04E");
            m_hashKeys.Add("E0_4F", "特殊键: End");

            m_hashKeys.Add("E0_50", "方向键: 下");
            m_hashKeys.Add("E0_51", "特殊键: Page Down");
            m_hashKeys.Add("E0_52", "特殊键: Insert");
            m_hashKeys.Add("E0_53", "特殊键: Delete");
            m_hashKeys.Add("E0_54", "未知: 0xE054");
            m_hashKeys.Add("E0_55", "未知: 0xE055");
            m_hashKeys.Add("E0_56", "特殊键: < > |");
            m_hashKeys.Add("E0_57", "F-Lock 键: 保存");
            m_hashKeys.Add("E0_58", "F-Lock 键: 打印");
            m_hashKeys.Add("E0_59", "未知: 0xE059");
            m_hashKeys.Add("E0_5A", "未知: 0xE05A");
            m_hashKeys.Add("E0_5B", "特殊键: 左 Windows");
            m_hashKeys.Add("E0_5C", "特殊键: 右 Windows");
            m_hashKeys.Add("E0_5D", "特殊键: Application");
            m_hashKeys.Add("E0_5E", "特殊键: Power");
            m_hashKeys.Add("E0_5F", "特殊键: Sleep");

            m_hashKeys.Add("E0_60", "未知: 0xE060");
            m_hashKeys.Add("E0_61", "未知: 0xE061");
            m_hashKeys.Add("E0_62", "未知: 0xE062");
            m_hashKeys.Add("E0_63", "特殊键: Wake（或 Fn）");
            m_hashKeys.Add("E0_64", "未知: 0xE064");
            m_hashKeys.Add("E0_65", "网页键: 搜索");
            m_hashKeys.Add("E0_66", "网页键: 收藏夹");
            m_hashKeys.Add("E0_67", "网页键: 刷新");
            m_hashKeys.Add("E0_68", "网页键: 停止");
            m_hashKeys.Add("E0_69", "网页键: 前进");
            m_hashKeys.Add("E0_6A", "网页键: 后退");
            m_hashKeys.Add("E0_6B", "应用键: 我的电脑");
            m_hashKeys.Add("E0_6C", "应用键: 邮件");
            m_hashKeys.Add("E0_6D", "应用键: 媒体选择");
            m_hashKeys.Add("E0_6E", "未知: 0xE06E");
            m_hashKeys.Add("E0_6F", "未知: 0xE06F");

            m_hashKeys.Add("E0_70", "未知: 0xE070");
            m_hashKeys.Add("E0_71", "未知: 0xE071");
            m_hashKeys.Add("E0_72", "未知: 0xE072");
            m_hashKeys.Add("E0_73", "未知: 0xE073");
            m_hashKeys.Add("E0_74", "未知: 0xE074");
            m_hashKeys.Add("E0_75", "未知: 0xE075");
            m_hashKeys.Add("E0_76", "未知: 0xE076");
            m_hashKeys.Add("E0_77", "未知: 0xE077");
            m_hashKeys.Add("E0_78", "未知: 0xE078");
            m_hashKeys.Add("E0_79", "未知: 0xE079");
            m_hashKeys.Add("E0_7A", "未知: 0xE07A");
            m_hashKeys.Add("E0_7B", "未知: 0xE07B");
            m_hashKeys.Add("E0_7C", "未知: 0xE07C");
            m_hashKeys.Add("E0_7D", "未知: 0xE07D");
            m_hashKeys.Add("E0_7E", "未知: 0xE07E");
            m_hashKeys.Add("E0_7F", "未知: 0xE07F");

            m_hashKeys.Add("E0_A4", "未知: 0xE0A4"); // Possibly Left MENU key
            m_hashKeys.Add("E0_A5", "未知: 0xE0A5"); // Possibly Right MENU key
            m_hashKeys.Add("E0_A6", "未知: 0xE0A6"); // Possibly Browser Back key
            m_hashKeys.Add("E0_A7", "未知: 0xE0A7"); // Possibly Browser Forward key
            m_hashKeys.Add("E0_A8", "未知: 0xE0A8"); // Possibly Browser Refresh key
            m_hashKeys.Add("E0_A9", "未知: 0xE0A9"); // Possibly Browser Stop key
            m_hashKeys.Add("E0_AA", "未知: 0xE0AA"); // Possibly Browser Search key
            m_hashKeys.Add("E0_AB", "未知: 0xE0AB"); // Possibly Browser Favorites key
            m_hashKeys.Add("E0_AC", "未知: 0xE0AC"); // Possibly Browser Start and Home key
            m_hashKeys.Add("E0_AD", "未知: 0xE0AD"); // Possibly Volume Mute key
            m_hashKeys.Add("E0_AE", "未知: 0xE0AE"); // Possibly Volume Down key
            m_hashKeys.Add("E0_AF", "未知: 0xE0AF"); // Possibly Volume Up key

            m_hashKeys.Add("E0_B0", "未知: 0xE0B0"); // Media: Next track (alternate)
            m_hashKeys.Add("E0_B1", "未知: 0xE0B1"); // Media: Previous track (alternate)
            m_hashKeys.Add("E0_B2", "未知: 0xE0B2"); // Media: Stop (alternate)
            m_hashKeys.Add("E0_B3", "未知: 0xE0B3"); // Media: Play/Pause (alternate)
            m_hashKeys.Add("E0_B4", "未知: 0xE0B4"); // App: Mail (alternate)
            m_hashKeys.Add("E0_B5", "未知: 0xE0B5"); // App: Select Media key
            m_hashKeys.Add("E0_B6", "未知: 0xE0B6"); // Start Application 1 key
            m_hashKeys.Add("E0_B7", "未知: 0xE0B7"); // Start Application 2 key
            m_hashKeys.Add("E0_B8", "未知: 0xE0B8"); // Reserved
            m_hashKeys.Add("E0_B9", "未知: 0xE0B9"); // Reserved
            m_hashKeys.Add("E0_BA", "未知: 0xE0BA"); // Used for miscellaneous characters; it can vary by keyboard.
            m_hashKeys.Add("E0_BB", "未知: 0xE0BB"); // For any country/region, the '+' key
            m_hashKeys.Add("E0_BC", "未知: 0xE0BC"); // For any country/region, the ',' key
            m_hashKeys.Add("E0_BD", "未知: 0xE0BD"); // For any country/region, the '-' key
            m_hashKeys.Add("E0_BE", "未知: 0xE0BE"); // For any country/region, the '.' key
            m_hashKeys.Add("E0_BF", "未知: 0xE0BF"); // Varies by keyboard

            m_hashKeys.Add("E0_C0", "未知: 0xE0C0"); // Unknown key

            m_hashKeys.Add("E0_DB", "未知: 0xE0BB"); // Varies by keyboard
            m_hashKeys.Add("E0_DC", "未知: 0xE0BC"); // Varies by keyboard
            m_hashKeys.Add("E0_DD", "未知: 0xE0BD"); // Varies by keyboard
            m_hashKeys.Add("E0_DE", "未知: 0xE0BE"); // Varies by keyboard
            m_hashKeys.Add("E0_DF", "未知: 0xE0BF"); // Varies by keyboard

            m_hashKeys.Add("E0_E1", "未知: 0xE0B1"); // Varies by keyboard
            m_hashKeys.Add("E0_E2", "未知: 0xE0B2"); // Varies by keyboard
            m_hashKeys.Add("E0_E3", "未知: 0xE0B3"); // Varies by keyboard
            m_hashKeys.Add("E0_E4", "未知: 0xE0B4"); // Varies by keyboard
                                                        
            m_hashKeys.Add("E0_F1", "特殊键: Hanja（韩文汉字）");
            m_hashKeys.Add("E0_F2", "特殊键: Hangul（韩文）");
        }

        // Dialog related events and overrides
        private void Dialog_Main_Load(object sender, System.EventArgs e)
        {
            Cursor = Cursors.WaitCursor;

            // Set up the hashtable and load the registy settings
            BuildParseTables();
            LoadRegistrySettings();

            // UI tweaking
            if (lvKeys.Items.Count > 0)
            {
                lvKeys.Items[0].Selected = true;
            }
            Cursor = Cursors.Default;
        }

        private void Dialog_Main_Closing(object sender, FormClosingEventArgs e)
        {
            // if anything has been added, edit'd or delete'd, ask if a save to the registry should be performed
            if (m_bDirty)
            {
                DialogResult dlgRes = MessageBox.Show("您已对按键映射列表进行了更改。\n\n是否现在更新注册表？", "SharpKeys", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button3);
                if (dlgRes == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                else if (dlgRes == DialogResult.Yes)
                {
                    // update the registry
                    SaveMappingsToRegistry();
                }
            }
            SaveRegistrySettings();
        }

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);

            // save the current window position/size whenever moved
            if (WindowState == FormWindowState.Normal)
            {
                m_rcWindow = DesktopBounds;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // resize the listview columns whenever sizeds
            lvcFrom.Width = lvKeys.Width / 2 - 2;
            lvcTo.Width = lvcFrom.Width - 2;

            // save the current window position/size whenever moved
            if (WindowState == FormWindowState.Normal)
            {
                m_rcWindow = DesktopBounds;
            }
        }


        // Other Events
        private void lvKeys_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            // UI stuff (to prevent editing or deleting a non-item
            if (lvKeys.SelectedItems.Count <= 0)
            {
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
            else
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void mnuPop_Popup(object sender, System.EventArgs e)
        {
            // UI stuff (to prevent editing or deleting a non-item
            if (lvKeys.SelectedItems.Count <= 0)
            {
                mniEdit.Enabled = false;
                mniDelete.Enabled = false;
            }
            else
            {
                mniEdit.Enabled = true;
                mniDelete.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
        private void btnAdd_Click(object sender, System.EventArgs e)
        {
            AddMapping();
        }

        private void mniAdd_Click(object sender, System.EventArgs e)
        {
            AddMapping();
        }

        private void btnEdit_Click(object sender, System.EventArgs e)
        {
            EditMapping();
        }

        private void mniEdit_Click(object sender, System.EventArgs e)
        {
            EditMapping();
        }

        private void lvKeys_DoubleClick(object sender, System.EventArgs e)
        {
            EditMapping();
        }

        private void btnDelete_Click(object sender, System.EventArgs e)
        {
            DeleteMapping();
        }

        private void mniDelete_Click(object sender, System.EventArgs e)
        {
            DeleteMapping();
        }

        private void btnDeleteAll_Click(object sender, System.EventArgs e)
        {
            DeleteAllMapping();
        }

        private void mniDeleteAll_Click(object sender, System.EventArgs e)
        {
            DeleteAllMapping();
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            SaveMappingsToRegistry();
        }

        private void urlMain_LinkClicked(object sender, System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
        {
            // open the home page
            System.Diagnostics.Process.Start(((LinkLabel)sender).Text);
        }

        private void Dialog_Main_Paint(object sender, PaintEventArgs e)
        {
            if (System.Windows.Forms.SystemInformation.HighContrast)
            { 
                return;
            }

            Rectangle rectangle = new Rectangle(0, 0, this.Width, this.Height);

            if ((rectangle.Width <= 0) && (rectangle.Height <= 0))
            {
                return;
            }

            Graphics graphics = e.Graphics;
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle,
                           Color.FromArgb(188, 188, 188), Color.FromArgb(225, 225, 225),
                           LinearGradientMode.ForwardDiagonal);

            graphics.FillRectangle(linearGradientBrush, rectangle);
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {
            if (System.Windows.Forms.SystemInformation.HighContrast)
            {
                return;
            }


            Rectangle rectangle = new Rectangle(0, 0, mainPanel.Width, mainPanel.Height);
            if ((rectangle.Width <= 0) && (rectangle.Height <= 0))
            {
                return;
            }

            Graphics graphics = e.Graphics;
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle,
                           Color.FromArgb(209, 221, 228), Color.FromArgb(237, 239, 247), //Color.FromArgb(236, 241, 243), 
                           LinearGradientMode.Vertical);

            graphics.FillRectangle(linearGradientBrush, rectangle);
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {
            if (System.Windows.Forms.SystemInformation.HighContrast)
            {
                return;
            }

            Graphics graphics = e.Graphics;

            Rectangle topRectangle = new Rectangle(0, 0, headerPanel.Width, headerPanel.Height / 2);
            Rectangle bottomRectangle = new Rectangle(0, topRectangle.Height, headerPanel.Width, headerPanel.Height - topRectangle.Height);
            LinearGradientBrush topGradientBrush = new LinearGradientBrush(topRectangle,
                           Color.FromArgb(165, 182, 206), Color.FromArgb(37, 81, 142),
                           LinearGradientMode.Vertical);

            LinearGradientBrush bottomGradientBrush = new LinearGradientBrush(bottomRectangle,
                           Color.FromArgb(13, 37, 90), Color.FromArgb(39, 37, 160),
                           LinearGradientMode.Vertical);

            graphics.FillRectangle(topGradientBrush, topRectangle);
            graphics.FillRectangle(bottomGradientBrush, bottomRectangle);

            displayProduct.ForeColor = Color.White;
        }

        private void Dialog_Main_Resize(object sender, EventArgs e)
        {
            this.Invalidate();
        }
    }
}
