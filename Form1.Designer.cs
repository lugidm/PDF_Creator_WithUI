namespace AdobeAutomationWithUI
{
    partial class MainFrame
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrame));
            textInputDirectory = new TextBox();
            buttonOpenFileExplorer = new Button();
            groupDataInput = new GroupBox();
            tableLayoutOutputAndControl = new TableLayoutPanel();
            flowFolderChooseList = new FlowLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            checkBox1 = new CheckBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            textBox1 = new TextBox();
            comboBoxChangeAllLanguages = new ComboBox();
            buttonChangeAllLanguages = new Button();
            tableLayoutPanelOutputModifications = new TableLayoutPanel();
            groupBoxCompression = new GroupBox();
            textBoxCompressionRate = new TextBox();
            comboBCompressionAlg = new ComboBox();
            groupBoxOverwrite = new GroupBox();
            radioBOverwriteAsk = new RadioButton();
            radioBOverwritePass = new RadioButton();
            radioBOverwriteOverwrite = new RadioButton();
            groupBoxDPI = new GroupBox();
            textBoxDPICorunner = new TextBox();
            label1 = new Label();
            textBoxDPIInput = new TextBox();
            checkBoxDPIEnabled = new CheckBox();
            textBoxConsole = new TextBox();
            buttonStart = new Button();
            buttonStop = new Button();
            toolTipDirectoryStructure = new ToolTip(components);
            tableLayoutPanel2 = new TableLayoutPanel();
            buttonPrepareFolders = new Button();
            groupDataInput.SuspendLayout();
            tableLayoutOutputAndControl.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanelOutputModifications.SuspendLayout();
            groupBoxCompression.SuspendLayout();
            groupBoxOverwrite.SuspendLayout();
            groupBoxDPI.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // textInputDirectory
            // 
            textInputDirectory.BorderStyle = BorderStyle.FixedSingle;
            textInputDirectory.Dock = DockStyle.Right;
            textInputDirectory.Location = new Point(195, 21);
            textInputDirectory.Margin = new Padding(20);
            textInputDirectory.MinimumSize = new Size(0, 24);
            textInputDirectory.Name = "textInputDirectory";
            textInputDirectory.PlaceholderText = "Input Directory";
            textInputDirectory.Size = new Size(600, 24);
            textInputDirectory.TabIndex = 0;
            toolTipDirectoryStructure.SetToolTip(textInputDirectory, resources.GetString("textInputDirectory.ToolTip"));
            textInputDirectory.KeyDown += textInputDirectory_KeyDown;
            // 
            // buttonOpenFileExplorer
            // 
            buttonOpenFileExplorer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonOpenFileExplorer.BackgroundImage = (Image)resources.GetObject("buttonOpenFileExplorer.BackgroundImage");
            buttonOpenFileExplorer.BackgroundImageLayout = ImageLayout.Zoom;
            buttonOpenFileExplorer.FlatAppearance.BorderSize = 0;
            buttonOpenFileExplorer.FlatStyle = FlatStyle.Popup;
            buttonOpenFileExplorer.Location = new Point(167, 21);
            buttonOpenFileExplorer.Margin = new Padding(20);
            buttonOpenFileExplorer.Name = "buttonOpenFileExplorer";
            buttonOpenFileExplorer.Padding = new Padding(5);
            buttonOpenFileExplorer.Size = new Size(24, 23);
            buttonOpenFileExplorer.TabIndex = 1;
            toolTipDirectoryStructure.SetToolTip(buttonOpenFileExplorer, resources.GetString("buttonOpenFileExplorer.ToolTip"));
            buttonOpenFileExplorer.UseVisualStyleBackColor = true;
            buttonOpenFileExplorer.Click += buttonOpenFileExplorer_Click;
            // 
            // groupDataInput
            // 
            groupDataInput.Controls.Add(textInputDirectory);
            groupDataInput.Controls.Add(buttonOpenFileExplorer);
            groupDataInput.Controls.Add(buttonPrepareFolders);
            groupDataInput.Dock = DockStyle.Top;
            groupDataInput.Location = new Point(0, 0);
            groupDataInput.Margin = new Padding(5);
            groupDataInput.Name = "groupDataInput";
            groupDataInput.Padding = new Padding(5);
            groupDataInput.Size = new Size(800, 49);
            groupDataInput.TabIndex = 2;
            groupDataInput.TabStop = false;
            groupDataInput.Text = "Input Directory";
            // 
            // tableLayoutOutputAndControl
            // 
            tableLayoutOutputAndControl.ColumnCount = 2;
            tableLayoutOutputAndControl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutOutputAndControl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutOutputAndControl.Controls.Add(flowFolderChooseList, 0, 1);
            tableLayoutOutputAndControl.Controls.Add(panel1, 0, 0);
            tableLayoutOutputAndControl.Controls.Add(tableLayoutPanelOutputModifications, 1, 1);
            tableLayoutOutputAndControl.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutOutputAndControl.Dock = DockStyle.Fill;
            tableLayoutOutputAndControl.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tableLayoutOutputAndControl.Location = new Point(0, 49);
            tableLayoutOutputAndControl.Name = "tableLayoutOutputAndControl";
            tableLayoutOutputAndControl.RowCount = 2;
            tableLayoutOutputAndControl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutOutputAndControl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutOutputAndControl.Size = new Size(800, 401);
            tableLayoutOutputAndControl.TabIndex = 3;
            // 
            // flowFolderChooseList
            // 
            flowFolderChooseList.AutoScroll = true;
            flowFolderChooseList.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowFolderChooseList.Dock = DockStyle.Fill;
            flowFolderChooseList.FlowDirection = FlowDirection.TopDown;
            flowFolderChooseList.Location = new Point(3, 43);
            flowFolderChooseList.Name = "flowFolderChooseList";
            flowFolderChooseList.Size = new Size(394, 355);
            flowFolderChooseList.TabIndex = 0;
            flowFolderChooseList.WrapContents = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(394, 34);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.Controls.Add(checkBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(394, 34);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Checked = true;
            checkBox1.CheckState = CheckState.Checked;
            checkBox1.Dock = DockStyle.Left;
            checkBox1.Location = new Point(3, 3);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(46, 28);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Alle";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(textBox1);
            flowLayoutPanel1.Controls.Add(comboBoxChangeAllLanguages);
            flowLayoutPanel1.Controls.Add(buttonChangeAllLanguages);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(81, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(310, 28);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Enabled = false;
            textBox1.Location = new Point(3, 7);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(122, 16);
            textBox1.TabIndex = 0;
            textBox1.Text = "Alle Sprachen auf";
            // 
            // comboBoxChangeAllLanguages
            // 
            comboBoxChangeAllLanguages.FormattingEnabled = true;
            comboBoxChangeAllLanguages.Location = new Point(131, 3);
            comboBoxChangeAllLanguages.Name = "comboBoxChangeAllLanguages";
            comboBoxChangeAllLanguages.Size = new Size(80, 23);
            comboBoxChangeAllLanguages.TabIndex = 1;
            // 
            // buttonChangeAllLanguages
            // 
            buttonChangeAllLanguages.FlatStyle = FlatStyle.Flat;
            buttonChangeAllLanguages.Location = new Point(217, 3);
            buttonChangeAllLanguages.Name = "buttonChangeAllLanguages";
            buttonChangeAllLanguages.Size = new Size(62, 24);
            buttonChangeAllLanguages.TabIndex = 2;
            buttonChangeAllLanguages.Text = "ändern";
            buttonChangeAllLanguages.UseVisualStyleBackColor = true;
            buttonChangeAllLanguages.Click += buttonChangeAllLanguages_Click;
            // 
            // tableLayoutPanelOutputModifications
            // 
            tableLayoutPanelOutputModifications.ColumnCount = 1;
            tableLayoutPanelOutputModifications.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelOutputModifications.Controls.Add(groupBoxCompression, 0, 1);
            tableLayoutPanelOutputModifications.Controls.Add(groupBoxOverwrite, 0, 0);
            tableLayoutPanelOutputModifications.Controls.Add(groupBoxDPI, 0, 2);
            tableLayoutPanelOutputModifications.Controls.Add(textBoxConsole, 0, 3);
            tableLayoutPanelOutputModifications.Dock = DockStyle.Fill;
            tableLayoutPanelOutputModifications.Location = new Point(403, 43);
            tableLayoutPanelOutputModifications.Name = "tableLayoutPanelOutputModifications";
            tableLayoutPanelOutputModifications.RowCount = 4;
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 13.4243851F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 13.4243822F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 13.4243822F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 59.72685F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanelOutputModifications.Size = new Size(394, 355);
            tableLayoutPanelOutputModifications.TabIndex = 2;
            // 
            // groupBoxCompression
            // 
            groupBoxCompression.Controls.Add(textBoxCompressionRate);
            groupBoxCompression.Controls.Add(comboBCompressionAlg);
            groupBoxCompression.Dock = DockStyle.Fill;
            groupBoxCompression.Location = new Point(3, 50);
            groupBoxCompression.Name = "groupBoxCompression";
            groupBoxCompression.Size = new Size(388, 41);
            groupBoxCompression.TabIndex = 0;
            groupBoxCompression.TabStop = false;
            groupBoxCompression.Text = "Kompression";
            // 
            // textBoxCompressionRate
            // 
            textBoxCompressionRate.Enabled = false;
            textBoxCompressionRate.Location = new Point(126, 15);
            textBoxCompressionRate.Name = "textBoxCompressionRate";
            textBoxCompressionRate.PlaceholderText = "0 = schlechte Qualität";
            textBoxCompressionRate.Size = new Size(134, 23);
            textBoxCompressionRate.TabIndex = 2;
            textBoxCompressionRate.Enter += textBoxCompressionRate_Enter;
            // 
            // comboBCompressionAlg
            // 
            comboBCompressionAlg.Anchor = AnchorStyles.Left;
            comboBCompressionAlg.FormattingEnabled = true;
            comboBCompressionAlg.Location = new Point(6, 15);
            comboBCompressionAlg.Name = "comboBCompressionAlg";
            comboBCompressionAlg.Size = new Size(118, 23);
            comboBCompressionAlg.TabIndex = 1;
            comboBCompressionAlg.SelectedIndexChanged += comboBCompressionAlg_SelectedIndexChanged;
            // 
            // groupBoxOverwrite
            // 
            groupBoxOverwrite.Controls.Add(radioBOverwriteAsk);
            groupBoxOverwrite.Controls.Add(radioBOverwritePass);
            groupBoxOverwrite.Controls.Add(radioBOverwriteOverwrite);
            groupBoxOverwrite.Dock = DockStyle.Fill;
            groupBoxOverwrite.Location = new Point(3, 3);
            groupBoxOverwrite.Name = "groupBoxOverwrite";
            groupBoxOverwrite.Size = new Size(388, 41);
            groupBoxOverwrite.TabIndex = 3;
            groupBoxOverwrite.TabStop = false;
            groupBoxOverwrite.Text = "Bestehende PDFs überschreiben";
            // 
            // radioBOverwriteAsk
            // 
            radioBOverwriteAsk.AutoSize = true;
            radioBOverwriteAsk.Dock = DockStyle.Left;
            radioBOverwriteAsk.Location = new Point(176, 19);
            radioBOverwriteAsk.Name = "radioBOverwriteAsk";
            radioBOverwriteAsk.Size = new Size(59, 19);
            radioBOverwriteAsk.TabIndex = 2;
            radioBOverwriteAsk.Text = "fragen";
            radioBOverwriteAsk.UseVisualStyleBackColor = true;
            radioBOverwriteAsk.CheckedChanged += radioBOverwriteAsk_CheckedChanged;
            // 
            // radioBOverwritePass
            // 
            radioBOverwritePass.AutoSize = true;
            radioBOverwritePass.Dock = DockStyle.Left;
            radioBOverwritePass.Location = new Point(46, 19);
            radioBOverwritePass.Name = "radioBOverwritePass";
            radioBOverwritePass.Size = new Size(130, 19);
            radioBOverwritePass.TabIndex = 1;
            radioBOverwritePass.Text = "nicht überschreiben";
            radioBOverwritePass.UseVisualStyleBackColor = true;
            radioBOverwritePass.CheckedChanged += radioBOverwritePass_CheckedChanged;
            // 
            // radioBOverwriteOverwrite
            // 
            radioBOverwriteOverwrite.AutoSize = true;
            radioBOverwriteOverwrite.Checked = true;
            radioBOverwriteOverwrite.Dock = DockStyle.Left;
            radioBOverwriteOverwrite.Location = new Point(3, 19);
            radioBOverwriteOverwrite.Name = "radioBOverwriteOverwrite";
            radioBOverwriteOverwrite.Size = new Size(43, 19);
            radioBOverwriteOverwrite.TabIndex = 0;
            radioBOverwriteOverwrite.TabStop = true;
            radioBOverwriteOverwrite.Text = "alle";
            radioBOverwriteOverwrite.UseVisualStyleBackColor = true;
            radioBOverwriteOverwrite.CheckedChanged += radioBOverwriteOverwrite_CheckedChanged;
            // 
            // groupBoxDPI
            // 
            groupBoxDPI.Controls.Add(textBoxDPICorunner);
            groupBoxDPI.Controls.Add(label1);
            groupBoxDPI.Controls.Add(textBoxDPIInput);
            groupBoxDPI.Controls.Add(checkBoxDPIEnabled);
            groupBoxDPI.Dock = DockStyle.Fill;
            groupBoxDPI.Location = new Point(3, 97);
            groupBoxDPI.Name = "groupBoxDPI";
            groupBoxDPI.Size = new Size(388, 41);
            groupBoxDPI.TabIndex = 4;
            groupBoxDPI.TabStop = false;
            groupBoxDPI.Text = "DPI anpassen (400x400 ist ausreichend)";
            // 
            // textBoxDPICorunner
            // 
            textBoxDPICorunner.Enabled = false;
            textBoxDPICorunner.Location = new Point(203, 14);
            textBoxDPICorunner.Name = "textBoxDPICorunner";
            textBoxDPICorunner.Size = new Size(99, 23);
            textBoxDPICorunner.TabIndex = 3;
            textBoxDPICorunner.TextChanged += textBox2_TextChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(184, 14);
            label1.Name = "label1";
            label1.Size = new Size(13, 15);
            label1.TabIndex = 2;
            label1.Text = "x";
            // 
            // textBoxDPIInput
            // 
            textBoxDPIInput.Enabled = false;
            textBoxDPIInput.Location = new Point(87, 14);
            textBoxDPIInput.Name = "textBoxDPIInput";
            textBoxDPIInput.PlaceholderText = "DPI z.B. 400";
            textBoxDPIInput.Size = new Size(89, 23);
            textBoxDPIInput.TabIndex = 1;
            textBoxDPIInput.WordWrap = false;
            textBoxDPIInput.TextChanged += textBoxDPIInput_TextChanged;
            // 
            // checkBoxDPIEnabled
            // 
            checkBoxDPIEnabled.Anchor = AnchorStyles.Left;
            checkBoxDPIEnabled.AutoSize = true;
            checkBoxDPIEnabled.Location = new Point(6, 14);
            checkBoxDPIEnabled.Name = "checkBoxDPIEnabled";
            checkBoxDPIEnabled.Size = new Size(77, 19);
            checkBoxDPIEnabled.TabIndex = 0;
            checkBoxDPIEnabled.Text = "aktivieren";
            checkBoxDPIEnabled.UseVisualStyleBackColor = true;
            checkBoxDPIEnabled.CheckedChanged += checkBoxDPIEnabled_CheckedChanged;
            // 
            // textBoxConsole
            // 
            textBoxConsole.AcceptsReturn = true;
            textBoxConsole.AcceptsTab = true;
            textBoxConsole.BorderStyle = BorderStyle.FixedSingle;
            textBoxConsole.Dock = DockStyle.Fill;
            textBoxConsole.Location = new Point(3, 144);
            textBoxConsole.MinimumSize = new Size(0, 50);
            textBoxConsole.Multiline = true;
            textBoxConsole.Name = "textBoxConsole";
            textBoxConsole.ScrollBars = ScrollBars.Vertical;
            textBoxConsole.Size = new Size(388, 208);
            textBoxConsole.TabIndex = 5;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = Color.DarkKhaki;
            buttonStart.Dock = DockStyle.Fill;
            buttonStart.Location = new Point(3, 3);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(191, 28);
            buttonStart.TabIndex = 0;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonStop
            // 
            buttonStop.BackColor = Color.RosyBrown;
            buttonStop.Dock = DockStyle.Fill;
            buttonStop.Enabled = false;
            buttonStop.Location = new Point(200, 3);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(191, 28);
            buttonStop.TabIndex = 1;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += buttonStop_Click;
            // 
            // toolTipDirectoryStructure
            // 
            toolTipDirectoryStructure.ToolTipIcon = ToolTipIcon.Info;
            toolTipDirectoryStructure.ToolTipTitle = "Directory Structure";
            toolTipDirectoryStructure.Popup += toolTipDirectoryStructure_Popup;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Controls.Add(buttonStop, 1, 0);
            tableLayoutPanel2.Controls.Add(buttonStart, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(403, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(394, 34);
            tableLayoutPanel2.TabIndex = 3;
            // 
            // buttonPrepareFolders
            // 
            buttonPrepareFolders.BackColor = Color.Cyan;
            buttonPrepareFolders.Dock = DockStyle.Left;
            buttonPrepareFolders.Location = new Point(5, 21);
            buttonPrepareFolders.Name = "buttonPrepareFolders";
            buttonPrepareFolders.Size = new Size(125, 23);
            buttonPrepareFolders.TabIndex = 2;
            buttonPrepareFolders.Text = "Ordner Vorbereiten";
            buttonPrepareFolders.UseVisualStyleBackColor = false;
            buttonPrepareFolders.Click += buttonPrepareFolders_Click;
            // 
            // MainFrame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutOutputAndControl);
            Controls.Add(groupDataInput);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainFrame";
            Text = "OCRAutomatisierung";
            groupDataInput.ResumeLayout(false);
            groupDataInput.PerformLayout();
            tableLayoutOutputAndControl.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            tableLayoutPanelOutputModifications.ResumeLayout(false);
            tableLayoutPanelOutputModifications.PerformLayout();
            groupBoxCompression.ResumeLayout(false);
            groupBoxCompression.PerformLayout();
            groupBoxOverwrite.ResumeLayout(false);
            groupBoxOverwrite.PerformLayout();
            groupBoxDPI.ResumeLayout(false);
            groupBoxDPI.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox textInputDirectory;
        private Button buttonOpenFileExplorer;
        private GroupBox groupDataInput;
        private TableLayoutPanel tableLayoutOutputAndControl;
        private FlowLayoutPanel flowFolderChooseList;
        private Panel panel1;
        private TextBox textBox1;
        private Button buttonChangeAllLanguages;
        private ComboBox comboBoxChangeAllLanguages;
        private GroupBox groupBoxOverwrite;
        private RadioButton radioBOverwriteOverwrite;
        private RadioButton radioBOverwriteAsk;
        private RadioButton radioBOverwritePass;
        private GroupBox groupBoxCompression;
        private TableLayoutPanel tableLayoutPanelOutputModifications;
        private ComboBox comboBCompressionAlg;
        private TextBox textBoxCompressionRate;
        private GroupBox groupBoxDPI;
        private TextBox textBoxDPIInput;
        private CheckBox checkBoxDPIEnabled;
        private Label label1;
        private TextBox textBoxDPICorunner;
        private Button buttonStop;
        private Button buttonStart;
        private CheckBox checkBox1;
        private TextBox textBoxConsole;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private ToolTip toolTipDirectoryStructure;
        private TableLayoutPanel tableLayoutPanel2;
        private Button buttonPrepareFolders;
    }
}
