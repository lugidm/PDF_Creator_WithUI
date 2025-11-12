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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFrame));
            textInputDirectory = new TextBox();
            buttonOpenFileExplorer = new Button();
            groupDataInput = new GroupBox();
            buttonPrepareFolders = new Button();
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
            groupBoxOverwrite = new GroupBox();
            radioBOverwriteAsk = new RadioButton();
            radioBOverwritePass = new RadioButton();
            radioBOverwriteOverwrite = new RadioButton();
            textBoxConsole = new TextBox();
            groupBoxCompression = new GroupBox();
            textBoxCompressionRate = new TextBox();
            comboBCompressionAlg = new ComboBox();
            groupBoxDPI = new GroupBox();
            textBoxDPICorunner = new TextBox();
            label1 = new Label();
            textBoxDPIInput = new TextBox();
            checkBoxDPIEnabled = new CheckBox();
            groupBox1 = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            buttonStop = new Button();
            buttonStart = new Button();
            comboBoxOCRMode = new ComboBox();
            groupDataInput.SuspendLayout();
            tableLayoutOutputAndControl.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanelOutputModifications.SuspendLayout();
            groupBoxOverwrite.SuspendLayout();
            groupBoxCompression.SuspendLayout();
            groupBoxDPI.SuspendLayout();
            groupBox1.SuspendLayout();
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
            groupDataInput.Size = new Size(800, 54);
            groupDataInput.TabIndex = 2;
            groupDataInput.TabStop = false;
            groupDataInput.Text = "Input Directory";
            // 
            // buttonPrepareFolders
            // 
            buttonPrepareFolders.BackColor = Color.Cyan;
            buttonPrepareFolders.Dock = DockStyle.Left;
            buttonPrepareFolders.Location = new Point(5, 21);
            buttonPrepareFolders.Name = "buttonPrepareFolders";
            buttonPrepareFolders.Size = new Size(125, 28);
            buttonPrepareFolders.TabIndex = 2;
            buttonPrepareFolders.Text = "Ordner Vorbereiten";
            buttonPrepareFolders.UseVisualStyleBackColor = false;
            buttonPrepareFolders.Click += buttonPrepareFolders_Click;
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
            tableLayoutOutputAndControl.Location = new Point(0, 54);
            tableLayoutOutputAndControl.Name = "tableLayoutOutputAndControl";
            tableLayoutOutputAndControl.RowCount = 2;
            tableLayoutOutputAndControl.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutOutputAndControl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutOutputAndControl.Size = new Size(800, 396);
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
            flowFolderChooseList.Size = new Size(394, 350);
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
            tableLayoutPanelOutputModifications.Controls.Add(groupBoxOverwrite, 0, 0);
            tableLayoutPanelOutputModifications.Controls.Add(textBoxConsole, 0, 4);
            tableLayoutPanelOutputModifications.Controls.Add(groupBoxCompression, 0, 1);
            tableLayoutPanelOutputModifications.Controls.Add(groupBoxDPI, 0, 2);
            tableLayoutPanelOutputModifications.Controls.Add(groupBox1, 0, 3);
            tableLayoutPanelOutputModifications.Dock = DockStyle.Fill;
            tableLayoutPanelOutputModifications.Location = new Point(403, 43);
            tableLayoutPanelOutputModifications.Name = "tableLayoutPanelOutputModifications";
            tableLayoutPanelOutputModifications.RowCount = 5;
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanelOutputModifications.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tableLayoutPanelOutputModifications.Size = new Size(394, 350);
            tableLayoutPanelOutputModifications.TabIndex = 2;
            // 
            // groupBoxOverwrite
            // 
            groupBoxOverwrite.Controls.Add(radioBOverwriteAsk);
            groupBoxOverwrite.Controls.Add(radioBOverwritePass);
            groupBoxOverwrite.Controls.Add(radioBOverwriteOverwrite);
            groupBoxOverwrite.Dock = DockStyle.Fill;
            groupBoxOverwrite.Location = new Point(3, 3);
            groupBoxOverwrite.Name = "groupBoxOverwrite";
            groupBoxOverwrite.Size = new Size(388, 46);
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
            radioBOverwriteAsk.Size = new Size(59, 24);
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
            radioBOverwritePass.Size = new Size(130, 24);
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
            radioBOverwriteOverwrite.Size = new Size(43, 24);
            radioBOverwriteOverwrite.TabIndex = 0;
            radioBOverwriteOverwrite.TabStop = true;
            radioBOverwriteOverwrite.Text = "alle";
            radioBOverwriteOverwrite.UseVisualStyleBackColor = true;
            radioBOverwriteOverwrite.CheckedChanged += radioBOverwriteOverwrite_CheckedChanged;
            // 
            // textBoxConsole
            // 
            textBoxConsole.AcceptsReturn = true;
            textBoxConsole.AcceptsTab = true;
            textBoxConsole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            textBoxConsole.BorderStyle = BorderStyle.FixedSingle;
            textBoxConsole.Location = new Point(3, 236);
            textBoxConsole.MinimumSize = new Size(30, 50);
            textBoxConsole.Multiline = true;
            textBoxConsole.Name = "textBoxConsole";
            textBoxConsole.ScrollBars = ScrollBars.Vertical;
            textBoxConsole.Size = new Size(388, 111);
            textBoxConsole.TabIndex = 5;
            // 
            // groupBoxCompression
            // 
            groupBoxCompression.Controls.Add(textBoxCompressionRate);
            groupBoxCompression.Controls.Add(comboBCompressionAlg);
            groupBoxCompression.Location = new Point(3, 55);
            groupBoxCompression.Name = "groupBoxCompression";
            groupBoxCompression.Size = new Size(388, 43);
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
            comboBCompressionAlg.Location = new Point(6, 16);
            comboBCompressionAlg.Name = "comboBCompressionAlg";
            comboBCompressionAlg.Size = new Size(118, 23);
            comboBCompressionAlg.TabIndex = 1;
            comboBCompressionAlg.SelectedIndexChanged += comboBCompressionAlg_SelectedIndexChanged;
            // 
            // groupBoxDPI
            // 
            groupBoxDPI.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            groupBoxDPI.Controls.Add(textBoxDPICorunner);
            groupBoxDPI.Controls.Add(label1);
            groupBoxDPI.Controls.Add(textBoxDPIInput);
            groupBoxDPI.Controls.Add(checkBoxDPIEnabled);
            groupBoxDPI.Location = new Point(3, 107);
            groupBoxDPI.Name = "groupBoxDPI";
            groupBoxDPI.Size = new Size(388, 46);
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
            label1.Location = new Point(184, 17);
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
            checkBoxDPIEnabled.Location = new Point(6, 17);
            checkBoxDPIEnabled.Name = "checkBoxDPIEnabled";
            checkBoxDPIEnabled.Size = new Size(77, 19);
            checkBoxDPIEnabled.TabIndex = 0;
            checkBoxDPIEnabled.Text = "aktivieren";
            checkBoxDPIEnabled.UseVisualStyleBackColor = true;
            checkBoxDPIEnabled.CheckedChanged += checkBoxDPIEnabled_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(comboBoxOCRMode);
            groupBox1.Location = new Point(3, 159);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(388, 46);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "OCR";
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
            // comboBoxOCRMode
            // 
            comboBoxOCRMode.FormattingEnabled = true;
            comboBoxOCRMode.Location = new Point(6, 17);
            comboBoxOCRMode.Name = "comboBoxOCRMode";
            comboBoxOCRMode.Size = new Size(376, 23);
            comboBoxOCRMode.TabIndex = 0;
            comboBoxOCRMode.SelectedIndexChanged += comboBoxOCRMode_SelectedIndexChanged;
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
            groupBoxOverwrite.ResumeLayout(false);
            groupBoxOverwrite.PerformLayout();
            groupBoxCompression.ResumeLayout(false);
            groupBoxCompression.PerformLayout();
            groupBoxDPI.ResumeLayout(false);
            groupBoxDPI.PerformLayout();
            groupBox1.ResumeLayout(false);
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
        private TableLayoutPanel tableLayoutPanel2;
        private Button buttonPrepareFolders;
        private GroupBox groupBox1;
        private ComboBox comboBoxOCRMode;
    }
}
