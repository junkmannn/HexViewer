namespace HexViewerTest
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRowHeadersRightMarginPlus = new System.Windows.Forms.Button();
            this.btnRowHeadersRightMarginMinus = new System.Windows.Forms.Button();
            this.btnColHeadersBottomMarginPlus = new System.Windows.Forms.Button();
            this.btnColHeadersBottomMarginMinus = new System.Windows.Forms.Button();
            this.btnHexAreaRightMarginPlus = new System.Windows.Forms.Button();
            this.btnHexAreaRightMarginMinus = new System.Windows.Forms.Button();
            this.btnHeadersForeColor = new System.Windows.Forms.Button();
            this.btnPrimarySelectionForeColor = new System.Windows.Forms.Button();
            this.btnSecondarySelectionForeColor = new System.Windows.Forms.Button();
            this.btnFontSizePlus = new System.Windows.Forms.Button();
            this.btnFontSizeMinus = new System.Windows.Forms.Button();
            this.btnForeColor = new System.Windows.Forms.Button();
            this.btnBackColor = new System.Windows.Forms.Button();
            this.btnVisible = new System.Windows.Forms.Button();
            this.btnByteSource = new System.Windows.Forms.Button();
            this.btnAutoScroll = new System.Windows.Forms.Button();
            this.btnDataRefreshRateMinus = new System.Windows.Forms.Button();
            this.btnDataRefreshRatePlus = new System.Windows.Forms.Button();
            this.hexViewer1 = new HexViewerTest.HexViewerByte();
            this.btnLineSpacingPlus = new System.Windows.Forms.Button();
            this.btnLineSpacingMinus = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            //
            // tableLayoutPanel1
            //
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.flowLayoutPanel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.hexViewer1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1003, 414);
            this.tableLayoutPanel1.TabIndex = 0;
            //
            // flowLayoutPanel1
            //
            this.flowLayoutPanel1.AutoSize = true;
            this.flowLayoutPanel1.Controls.Add(this.btnRowHeadersRightMarginPlus);
            this.flowLayoutPanel1.Controls.Add(this.btnRowHeadersRightMarginMinus);
            this.flowLayoutPanel1.Controls.Add(this.btnColHeadersBottomMarginPlus);
            this.flowLayoutPanel1.Controls.Add(this.btnColHeadersBottomMarginMinus);
            this.flowLayoutPanel1.Controls.Add(this.btnHexAreaRightMarginPlus);
            this.flowLayoutPanel1.Controls.Add(this.btnHexAreaRightMarginMinus);
            this.flowLayoutPanel1.Controls.Add(this.btnHeadersForeColor);
            this.flowLayoutPanel1.Controls.Add(this.btnPrimarySelectionForeColor);
            this.flowLayoutPanel1.Controls.Add(this.btnSecondarySelectionForeColor);
            this.flowLayoutPanel1.Controls.Add(this.btnFontSizePlus);
            this.flowLayoutPanel1.Controls.Add(this.btnFontSizeMinus);
            this.flowLayoutPanel1.Controls.Add(this.btnForeColor);
            this.flowLayoutPanel1.Controls.Add(this.btnBackColor);
            this.flowLayoutPanel1.Controls.Add(this.btnVisible);
            this.flowLayoutPanel1.Controls.Add(this.btnByteSource);
            this.flowLayoutPanel1.Controls.Add(this.btnAutoScroll);
            this.flowLayoutPanel1.Controls.Add(this.btnDataRefreshRateMinus);
            this.flowLayoutPanel1.Controls.Add(this.btnDataRefreshRatePlus);
            this.flowLayoutPanel1.Controls.Add(this.btnLineSpacingPlus);
            this.flowLayoutPanel1.Controls.Add(this.btnLineSpacingMinus);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(989, 87);
            this.flowLayoutPanel1.TabIndex = 2;
            //
            // btnRowHeadersRightMarginPlus
            //
            this.btnRowHeadersRightMarginPlus.AutoSize = true;
            this.btnRowHeadersRightMarginPlus.Location = new System.Drawing.Point(3, 3);
            this.btnRowHeadersRightMarginPlus.Name = "btnRowHeadersRightMarginPlus";
            this.btnRowHeadersRightMarginPlus.Size = new System.Drawing.Size(148, 23);
            this.btnRowHeadersRightMarginPlus.TabIndex = 3;
            this.btnRowHeadersRightMarginPlus.Text = "RowHeadersRightMargin++";
            this.btnRowHeadersRightMarginPlus.UseVisualStyleBackColor = true;
            this.btnRowHeadersRightMarginPlus.Click += new System.EventHandler(this.btnRowHeadersRightMarginPlus_Click);
            this.btnRowHeadersRightMarginPlus.MouseEnter += new System.EventHandler(this.btnRowHeadersRightMarginPlus_MouseEnter);
            //
            // btnRowHeadersRightMarginMinus
            //
            this.btnRowHeadersRightMarginMinus.AutoSize = true;
            this.btnRowHeadersRightMarginMinus.Location = new System.Drawing.Point(157, 3);
            this.btnRowHeadersRightMarginMinus.Name = "btnRowHeadersRightMarginMinus";
            this.btnRowHeadersRightMarginMinus.Size = new System.Drawing.Size(142, 23);
            this.btnRowHeadersRightMarginMinus.TabIndex = 4;
            this.btnRowHeadersRightMarginMinus.Text = "RowHeadersRightMargin--";
            this.btnRowHeadersRightMarginMinus.UseVisualStyleBackColor = true;
            this.btnRowHeadersRightMarginMinus.Click += new System.EventHandler(this.btnRowHeadersRightMarginMinus_Click);
            this.btnRowHeadersRightMarginMinus.MouseEnter += new System.EventHandler(this.btnRowHeadersRightMarginMinus_MouseEnter);
            //
            // btnColHeadersBottomMarginPlus
            //
            this.btnColHeadersBottomMarginPlus.AutoSize = true;
            this.btnColHeadersBottomMarginPlus.Location = new System.Drawing.Point(305, 3);
            this.btnColHeadersBottomMarginPlus.Name = "btnColHeadersBottomMarginPlus";
            this.btnColHeadersBottomMarginPlus.Size = new System.Drawing.Size(149, 23);
            this.btnColHeadersBottomMarginPlus.TabIndex = 17;
            this.btnColHeadersBottomMarginPlus.Text = "ColHeadersBottomMargin++";
            this.btnColHeadersBottomMarginPlus.UseVisualStyleBackColor = true;
            this.btnColHeadersBottomMarginPlus.Click += new System.EventHandler(this.btnColHeadersBottomMarginPlus_Click);
            this.btnColHeadersBottomMarginPlus.MouseEnter += new System.EventHandler(this.btnColHeadersBottomMarginPlus_MouseEnter);
            //
            // btnColHeadersBottomMarginMinus
            //
            this.btnColHeadersBottomMarginMinus.AutoSize = true;
            this.btnColHeadersBottomMarginMinus.Location = new System.Drawing.Point(460, 3);
            this.btnColHeadersBottomMarginMinus.Name = "btnColHeadersBottomMarginMinus";
            this.btnColHeadersBottomMarginMinus.Size = new System.Drawing.Size(143, 23);
            this.btnColHeadersBottomMarginMinus.TabIndex = 16;
            this.btnColHeadersBottomMarginMinus.Text = "ColHeadersBottomMargin--";
            this.btnColHeadersBottomMarginMinus.UseVisualStyleBackColor = true;
            this.btnColHeadersBottomMarginMinus.Click += new System.EventHandler(this.btnColHeadersBottomMarginMinus_Click);
            this.btnColHeadersBottomMarginMinus.MouseEnter += new System.EventHandler(this.btnColHeadersBottomMarginMinus_MouseEnter);
            //
            // btnHexAreaRightMarginPlus
            //
            this.btnHexAreaRightMarginPlus.AutoSize = true;
            this.btnHexAreaRightMarginPlus.Location = new System.Drawing.Point(609, 3);
            this.btnHexAreaRightMarginPlus.Name = "btnHexAreaRightMarginPlus";
            this.btnHexAreaRightMarginPlus.Size = new System.Drawing.Size(127, 23);
            this.btnHexAreaRightMarginPlus.TabIndex = 15;
            this.btnHexAreaRightMarginPlus.Text = "HexAreaRightMargin++";
            this.btnHexAreaRightMarginPlus.UseVisualStyleBackColor = true;
            this.btnHexAreaRightMarginPlus.Click += new System.EventHandler(this.btnHexAreaRightMarginPlus_Click);
            this.btnHexAreaRightMarginPlus.MouseEnter += new System.EventHandler(this.btnHexAreaRightMarginPlus_MouseEnter);
            //
            // btnHexAreaRightMarginMinus
            //
            this.btnHexAreaRightMarginMinus.AutoSize = true;
            this.btnHexAreaRightMarginMinus.Location = new System.Drawing.Point(742, 3);
            this.btnHexAreaRightMarginMinus.Name = "btnHexAreaRightMarginMinus";
            this.btnHexAreaRightMarginMinus.Size = new System.Drawing.Size(121, 23);
            this.btnHexAreaRightMarginMinus.TabIndex = 14;
            this.btnHexAreaRightMarginMinus.Text = "HexAreaRightMargin--";
            this.btnHexAreaRightMarginMinus.UseVisualStyleBackColor = true;
            this.btnHexAreaRightMarginMinus.Click += new System.EventHandler(this.btnHexAreaRightMarginMinus_Click);
            this.btnHexAreaRightMarginMinus.MouseEnter += new System.EventHandler(this.btnHexAreaRightMarginMinus_MouseEnter);
            //
            // btnHeadersForeColor
            //
            this.btnHeadersForeColor.AutoSize = true;
            this.btnHeadersForeColor.Location = new System.Drawing.Point(869, 3);
            this.btnHeadersForeColor.Name = "btnHeadersForeColor";
            this.btnHeadersForeColor.Size = new System.Drawing.Size(114, 23);
            this.btnHeadersForeColor.TabIndex = 13;
            this.btnHeadersForeColor.Text = "HeadersForeColor";
            this.btnHeadersForeColor.UseVisualStyleBackColor = true;
            this.btnHeadersForeColor.Click += new System.EventHandler(this.btnHeadersForeColor_Click);
            this.btnHeadersForeColor.MouseEnter += new System.EventHandler(this.btnHeadersForeColor_MouseEnter);
            //
            // btnPrimarySelectionForeColor
            //
            this.btnPrimarySelectionForeColor.AutoSize = true;
            this.btnPrimarySelectionForeColor.Location = new System.Drawing.Point(3, 32);
            this.btnPrimarySelectionForeColor.Name = "btnPrimarySelectionForeColor";
            this.btnPrimarySelectionForeColor.Size = new System.Drawing.Size(140, 23);
            this.btnPrimarySelectionForeColor.TabIndex = 12;
            this.btnPrimarySelectionForeColor.Text = "PrimarySelectionForeColor";
            this.btnPrimarySelectionForeColor.UseVisualStyleBackColor = true;
            this.btnPrimarySelectionForeColor.Click += new System.EventHandler(this.btnPrimarySelectionForeColor_Click);
            this.btnPrimarySelectionForeColor.MouseEnter += new System.EventHandler(this.btnPrimarySelectionForeColor_MouseEnter);
            //
            // btnSecondarySelectionForeColor
            //
            this.btnSecondarySelectionForeColor.AutoSize = true;
            this.btnSecondarySelectionForeColor.Location = new System.Drawing.Point(149, 32);
            this.btnSecondarySelectionForeColor.Name = "btnSecondarySelectionForeColor";
            this.btnSecondarySelectionForeColor.Size = new System.Drawing.Size(157, 23);
            this.btnSecondarySelectionForeColor.TabIndex = 10;
            this.btnSecondarySelectionForeColor.Text = "SecondarySelectionForeColor";
            this.btnSecondarySelectionForeColor.UseVisualStyleBackColor = true;
            this.btnSecondarySelectionForeColor.Click += new System.EventHandler(this.btnSecondarySelectionForeColor_Click);
            this.btnSecondarySelectionForeColor.MouseEnter += new System.EventHandler(this.btnSecondarySelectionForeColor_MouseEnter);
            //
            // btnFontSizePlus
            //
            this.btnFontSizePlus.AutoSize = true;
            this.btnFontSizePlus.Location = new System.Drawing.Point(312, 32);
            this.btnFontSizePlus.Name = "btnFontSizePlus";
            this.btnFontSizePlus.Size = new System.Drawing.Size(76, 23);
            this.btnFontSizePlus.TabIndex = 9;
            this.btnFontSizePlus.Text = "Font(Size)++";
            this.btnFontSizePlus.UseVisualStyleBackColor = true;
            this.btnFontSizePlus.Click += new System.EventHandler(this.btnFontSizePlus_Click);
            this.btnFontSizePlus.MouseEnter += new System.EventHandler(this.btnFontSizePlus_MouseEnter);
            //
            // btnFontSizeMinus
            //
            this.btnFontSizeMinus.AutoSize = true;
            this.btnFontSizeMinus.Location = new System.Drawing.Point(394, 32);
            this.btnFontSizeMinus.Name = "btnFontSizeMinus";
            this.btnFontSizeMinus.Size = new System.Drawing.Size(75, 23);
            this.btnFontSizeMinus.TabIndex = 6;
            this.btnFontSizeMinus.Text = "Font(Size)--";
            this.btnFontSizeMinus.UseVisualStyleBackColor = true;
            this.btnFontSizeMinus.Click += new System.EventHandler(this.btnFontSizeMinus_Click);
            this.btnFontSizeMinus.MouseEnter += new System.EventHandler(this.btnFontSizeMinus_MouseEnter);
            //
            // btnForeColor
            //
            this.btnForeColor.AutoSize = true;
            this.btnForeColor.Location = new System.Drawing.Point(475, 32);
            this.btnForeColor.Name = "btnForeColor";
            this.btnForeColor.Size = new System.Drawing.Size(75, 23);
            this.btnForeColor.TabIndex = 7;
            this.btnForeColor.Text = "ForeColor";
            this.btnForeColor.UseVisualStyleBackColor = true;
            this.btnForeColor.Click += new System.EventHandler(this.btnForeColor_Click);
            this.btnForeColor.MouseEnter += new System.EventHandler(this.btnForeColor_MouseEnter);
            //
            // btnBackColor
            //
            this.btnBackColor.AutoSize = true;
            this.btnBackColor.Location = new System.Drawing.Point(556, 32);
            this.btnBackColor.Name = "btnBackColor";
            this.btnBackColor.Size = new System.Drawing.Size(75, 23);
            this.btnBackColor.TabIndex = 8;
            this.btnBackColor.Text = "BackColor";
            this.btnBackColor.UseVisualStyleBackColor = true;
            this.btnBackColor.Click += new System.EventHandler(this.btnBackColor_Click);
            this.btnBackColor.MouseEnter += new System.EventHandler(this.btnBackColor_MouseEnter);
            //
            // btnVisible
            //
            this.btnVisible.AutoSize = true;
            this.btnVisible.Location = new System.Drawing.Point(637, 32);
            this.btnVisible.Name = "btnVisible";
            this.btnVisible.Size = new System.Drawing.Size(75, 23);
            this.btnVisible.TabIndex = 18;
            this.btnVisible.Text = "Visible";
            this.btnVisible.UseVisualStyleBackColor = true;
            this.btnVisible.Click += new System.EventHandler(this.btnVisible_Click);
            //
            // btnByteSource
            //
            this.btnByteSource.AutoSize = true;
            this.btnByteSource.Location = new System.Drawing.Point(718, 32);
            this.btnByteSource.Name = "btnByteSource";
            this.btnByteSource.Size = new System.Drawing.Size(75, 23);
            this.btnByteSource.TabIndex = 19;
            this.btnByteSource.Text = "ByteSource";
            this.btnByteSource.UseVisualStyleBackColor = true;
            this.btnByteSource.Click += new System.EventHandler(this.btnByteSource_Click);
            //
            // btnAutoScroll
            //
            this.btnAutoScroll.AutoSize = true;
            this.btnAutoScroll.Location = new System.Drawing.Point(799, 32);
            this.btnAutoScroll.Name = "btnAutoScroll";
            this.btnAutoScroll.Size = new System.Drawing.Size(75, 23);
            this.btnAutoScroll.TabIndex = 20;
            this.btnAutoScroll.Text = "AutoScroll";
            this.btnAutoScroll.UseVisualStyleBackColor = true;
            this.btnAutoScroll.Click += new System.EventHandler(this.btnAutoScroll_Click);
            this.btnAutoScroll.MouseEnter += new System.EventHandler(this.btnAutoScroll_MouseEnter);
            //
            // btnDataRefreshRateMinus
            //
            this.btnDataRefreshRateMinus.AutoSize = true;
            this.btnDataRefreshRateMinus.Location = new System.Drawing.Point(880, 32);
            this.btnDataRefreshRateMinus.Name = "btnDataRefreshRateMinus";
            this.btnDataRefreshRateMinus.Size = new System.Drawing.Size(106, 23);
            this.btnDataRefreshRateMinus.TabIndex = 21;
            this.btnDataRefreshRateMinus.Text = "DataRefreshRate--";
            this.btnDataRefreshRateMinus.UseVisualStyleBackColor = true;
            this.btnDataRefreshRateMinus.Click += new System.EventHandler(this.btnDataRefreshRateMinus_Click);
            this.btnDataRefreshRateMinus.MouseEnter += new System.EventHandler(this.btnDataRefreshRateMinus_MouseEnter);
            //
            // btnDataRefreshRatePlus
            //
            this.btnDataRefreshRatePlus.AutoSize = true;
            this.btnDataRefreshRatePlus.Location = new System.Drawing.Point(3, 61);
            this.btnDataRefreshRatePlus.Name = "btnDataRefreshRatePlus";
            this.btnDataRefreshRatePlus.Size = new System.Drawing.Size(112, 23);
            this.btnDataRefreshRatePlus.TabIndex = 22;
            this.btnDataRefreshRatePlus.Text = "DataRefreshRate++";
            this.btnDataRefreshRatePlus.UseVisualStyleBackColor = true;
            this.btnDataRefreshRatePlus.Click += new System.EventHandler(this.btnDataRefreshRatePlus_Click);
            this.btnDataRefreshRatePlus.MouseEnter += new System.EventHandler(this.btnDataRefreshRatePlus_MouseEnter);
            //
            // hexViewer1
            //
            this.hexViewer1.ByteSource = null;
            this.hexViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hexViewer1.Location = new System.Drawing.Point(0, 93);
            this.hexViewer1.Name = "hexViewer1";
            this.hexViewer1.Size = new System.Drawing.Size(1003, 321);
            this.hexViewer1.TabIndex = 3;
            this.hexViewer1.Text = "hexViewer1";
            this.hexViewer1.SelectionChanged += new System.EventHandler(this.hexViewer1_SelectionChanged);
            //
            // btnLineSpacingPlus
            //
            this.btnLineSpacingPlus.AutoSize = true;
            this.btnLineSpacingPlus.Location = new System.Drawing.Point(121, 61);
            this.btnLineSpacingPlus.Name = "btnLineSpacingPlus";
            this.btnLineSpacingPlus.Size = new System.Drawing.Size(88, 23);
            this.btnLineSpacingPlus.TabIndex = 23;
            this.btnLineSpacingPlus.Text = "LineSpacing++";
            this.btnLineSpacingPlus.UseVisualStyleBackColor = true;
            this.btnLineSpacingPlus.Click += new System.EventHandler(this.btnLineSpacingPlus_Click);
            this.btnLineSpacingPlus.MouseEnter += new System.EventHandler(this.btnLineSpacingPlus_MouseEnter);
            //
            // btnLineSpacingMinus
            //
            this.btnLineSpacingMinus.AutoSize = true;
            this.btnLineSpacingMinus.Location = new System.Drawing.Point(215, 61);
            this.btnLineSpacingMinus.Name = "btnLineSpacingMinus";
            this.btnLineSpacingMinus.Size = new System.Drawing.Size(82, 23);
            this.btnLineSpacingMinus.TabIndex = 24;
            this.btnLineSpacingMinus.Text = "LineSpacing--";
            this.btnLineSpacingMinus.UseVisualStyleBackColor = true;
            this.btnLineSpacingMinus.Click += new System.EventHandler(this.btnLineSpacingMinus_Click);
            this.btnLineSpacingMinus.MouseEnter += new System.EventHandler(this.btnLineSpacingMinus_MouseEnter);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 414);
            this.Controls.Add(this.tableLayoutPanel1);
            this.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Name = "Form1";
            this.Text = "Form1";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private HexViewerByte hexViewer1;
        private System.Windows.Forms.Button btnRowHeadersRightMarginPlus;
        private System.Windows.Forms.Button btnRowHeadersRightMarginMinus;
        private System.Windows.Forms.Button btnColHeadersBottomMarginPlus;
        private System.Windows.Forms.Button btnColHeadersBottomMarginMinus;
        private System.Windows.Forms.Button btnHexAreaRightMarginPlus;
        private System.Windows.Forms.Button btnHexAreaRightMarginMinus;
        private System.Windows.Forms.Button btnHeadersForeColor;
        private System.Windows.Forms.Button btnPrimarySelectionForeColor;
        private System.Windows.Forms.Button btnSecondarySelectionForeColor;
        private System.Windows.Forms.Button btnFontSizePlus;
        private System.Windows.Forms.Button btnFontSizeMinus;
        private System.Windows.Forms.Button btnForeColor;
        private System.Windows.Forms.Button btnBackColor;
        private System.Windows.Forms.Button btnVisible;
        private System.Windows.Forms.Button btnByteSource;
        private System.Windows.Forms.Button btnAutoScroll;
        private System.Windows.Forms.Button btnDataRefreshRateMinus;
        private System.Windows.Forms.Button btnDataRefreshRatePlus;
        private System.Windows.Forms.Button btnLineSpacingPlus;
        private System.Windows.Forms.Button btnLineSpacingMinus;
    }
}

