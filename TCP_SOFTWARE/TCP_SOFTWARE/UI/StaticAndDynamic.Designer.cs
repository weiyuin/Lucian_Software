namespace TCP_SOFTWARE.UI
{
    partial class StaticAndDynamic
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
            this.btnGenerate = new System.Windows.Forms.Button();
            this.dgvStatic = new System.Windows.Forms.DataGridView();
            this.staticX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.staticY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.txtX = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtY = new System.Windows.Forms.TextBox();
            this.btnExportExcelFileStatic = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvDynamic = new System.Windows.Forms.DataGridView();
            this.dynamicX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dynamicY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtStaticDeltaX = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtStaticDeltaY = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDynamicY = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDynamicX = new System.Windows.Forms.TextBox();
            this.btnExportExcelFileDynamic = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatic)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDynamic)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnGenerate.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerate.Location = new System.Drawing.Point(17, 525);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(242, 41);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = "Create";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // dgvStatic
            // 
            this.dgvStatic.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatic.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatic.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.staticX,
            this.staticY});
            this.dgvStatic.Location = new System.Drawing.Point(469, 49);
            this.dgvStatic.Name = "dgvStatic";
            this.dgvStatic.RowHeadersWidth = 51;
            this.dgvStatic.RowTemplate.Height = 24;
            this.dgvStatic.Size = new System.Drawing.Size(350, 790);
            this.dgvStatic.TabIndex = 1;
            // 
            // staticX
            // 
            this.staticX.HeaderText = "X";
            this.staticX.MinimumWidth = 6;
            this.staticX.Name = "staticX";
            // 
            // staticY
            // 
            this.staticY.HeaderText = "Y";
            this.staticY.MinimumWidth = 6;
            this.staticY.Name = "staticY";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "X";
            // 
            // txtX
            // 
            this.txtX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtX.Location = new System.Drawing.Point(94, 12);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(232, 30);
            this.txtX.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Y";
            // 
            // txtY
            // 
            this.txtY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtY.Location = new System.Drawing.Point(94, 58);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(232, 30);
            this.txtY.TabIndex = 3;
            // 
            // btnExportExcelFileStatic
            // 
            this.btnExportExcelFileStatic.Location = new System.Drawing.Point(17, 581);
            this.btnExportExcelFileStatic.Name = "btnExportExcelFileStatic";
            this.btnExportExcelFileStatic.Size = new System.Drawing.Size(242, 41);
            this.btnExportExcelFileStatic.TabIndex = 0;
            this.btnExportExcelFileStatic.Text = "Export Excel File Static";
            this.btnExportExcelFileStatic.UseVisualStyleBackColor = true;
            this.btnExportExcelFileStatic.Click += new System.EventHandler(this.btnExportExcelFileStatic_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(598, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 32);
            this.label3.TabIndex = 2;
            this.label3.Text = "Static";
            // 
            // dgvDynamic
            // 
            this.dgvDynamic.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDynamic.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDynamic.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dynamicX,
            this.dynamicY});
            this.dgvDynamic.Location = new System.Drawing.Point(830, 49);
            this.dgvDynamic.Name = "dgvDynamic";
            this.dgvDynamic.RowHeadersWidth = 51;
            this.dgvDynamic.RowTemplate.Height = 24;
            this.dgvDynamic.Size = new System.Drawing.Size(350, 790);
            this.dgvDynamic.TabIndex = 1;
            // 
            // dynamicX
            // 
            this.dynamicX.HeaderText = "X";
            this.dynamicX.MinimumWidth = 6;
            this.dynamicX.Name = "dynamicX";
            // 
            // dynamicY
            // 
            this.dynamicY.HeaderText = "Y";
            this.dynamicY.MinimumWidth = 6;
            this.dynamicY.Name = "dynamicY";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(959, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 32);
            this.label4.TabIndex = 2;
            this.label4.Text = "Dynamic";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 25);
            this.label5.TabIndex = 2;
            this.label5.Text = "Delta X";
            // 
            // txtStaticDeltaX
            // 
            this.txtStaticDeltaX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStaticDeltaX.Location = new System.Drawing.Point(88, 39);
            this.txtStaticDeltaX.Name = "txtStaticDeltaX";
            this.txtStaticDeltaX.Size = new System.Drawing.Size(221, 30);
            this.txtStaticDeltaX.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "Delta Y";
            // 
            // txtStaticDeltaY
            // 
            this.txtStaticDeltaY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStaticDeltaY.Location = new System.Drawing.Point(88, 85);
            this.txtStaticDeltaY.Name = "txtStaticDeltaY";
            this.txtStaticDeltaY.Size = new System.Drawing.Size(221, 30);
            this.txtStaticDeltaY.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtStaticDeltaY);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtStaticDeltaX);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(17, 111);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(315, 127);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Static";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtDynamicY);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtDynamicX);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(17, 279);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(315, 127);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Dynamic";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 42);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 25);
            this.label7.TabIndex = 2;
            this.label7.Text = "Delta X";
            // 
            // txtDynamicY
            // 
            this.txtDynamicY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDynamicY.Location = new System.Drawing.Point(88, 85);
            this.txtDynamicY.Name = "txtDynamicY";
            this.txtDynamicY.Size = new System.Drawing.Size(221, 30);
            this.txtDynamicY.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 88);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 25);
            this.label8.TabIndex = 2;
            this.label8.Text = "Delta Y";
            // 
            // txtDynamicX
            // 
            this.txtDynamicX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDynamicX.Location = new System.Drawing.Point(88, 39);
            this.txtDynamicX.Name = "txtDynamicX";
            this.txtDynamicX.Size = new System.Drawing.Size(221, 30);
            this.txtDynamicX.TabIndex = 3;
            // 
            // btnExportExcelFileDynamic
            // 
            this.btnExportExcelFileDynamic.Location = new System.Drawing.Point(17, 637);
            this.btnExportExcelFileDynamic.Name = "btnExportExcelFileDynamic";
            this.btnExportExcelFileDynamic.Size = new System.Drawing.Size(242, 41);
            this.btnExportExcelFileDynamic.TabIndex = 0;
            this.btnExportExcelFileDynamic.Text = "Export Excel File Dynamic";
            this.btnExportExcelFileDynamic.UseVisualStyleBackColor = true;
            this.btnExportExcelFileDynamic.Click += new System.EventHandler(this.btnExportExcelFileDynamic_Click);
            // 
            // StaticAndDynamic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1191, 859);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtY);
            this.Controls.Add(this.txtX);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvDynamic);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvStatic);
            this.Controls.Add(this.btnExportExcelFileDynamic);
            this.Controls.Add(this.btnExportExcelFileStatic);
            this.Controls.Add(this.btnGenerate);
            this.Name = "StaticAndDynamic";
            this.Text = "Static And Dynamic";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatic)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDynamic)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.DataGridView dgvStatic;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.Button btnExportExcelFileStatic;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvDynamic;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtStaticDeltaX;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStaticDeltaY;
        private System.Windows.Forms.DataGridViewTextBoxColumn staticX;
        private System.Windows.Forms.DataGridViewTextBoxColumn staticY;
        private System.Windows.Forms.DataGridViewTextBoxColumn dynamicX;
        private System.Windows.Forms.DataGridViewTextBoxColumn dynamicY;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDynamicY;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDynamicX;
        private System.Windows.Forms.Button btnExportExcelFileDynamic;
    }
}