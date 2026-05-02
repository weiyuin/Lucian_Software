namespace TCP_SOFTWARE
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btn_RUN = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_Delimiter = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBox_IsSignalOnly = new System.Windows.Forms.CheckBox();
            this.num_Index = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_ApplyCondition = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_Expected = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listBox_HistorySendRecv = new System.Windows.Forms.ListBox();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_SelectTxtFile = new System.Windows.Forms.Button();
            this.btn_DisableAuto = new System.Windows.Forms.Button();
            this.btn_EnableAuto = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_FilePath = new System.Windows.Forms.TextBox();
            this.btn_STOP = new System.Windows.Forms.Button();
            this.btn_ManualSend = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_Cmd = new System.Windows.Forms.TextBox();
            this.btn_StartConnection = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_IP = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txt_Port = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_CloseConnection = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_Index)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_RUN
            // 
            this.btn_RUN.BackColor = System.Drawing.Color.Lime;
            this.btn_RUN.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_RUN.ForeColor = System.Drawing.Color.Black;
            this.btn_RUN.Location = new System.Drawing.Point(12, 740);
            this.btn_RUN.Name = "btn_RUN";
            this.btn_RUN.Size = new System.Drawing.Size(213, 87);
            this.btn_RUN.TabIndex = 0;
            this.btn_RUN.Text = "CHẠY AUTO";
            this.btn_RUN.UseVisualStyleBackColor = false;
            this.btn_RUN.Click += new System.EventHandler(this.btn_RUN_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(254, 30);
            this.label4.TabIndex = 1;
            this.label4.Text = "Phân tách ký tự bằng:";
            // 
            // txt_Delimiter
            // 
            this.txt_Delimiter.Location = new System.Drawing.Point(299, 47);
            this.txt_Delimiter.Name = "txt_Delimiter";
            this.txt_Delimiter.Size = new System.Drawing.Size(120, 33);
            this.txt_Delimiter.TabIndex = 2;
            this.txt_Delimiter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox1.Controls.Add(this.checkBox_IsSignalOnly);
            this.groupBox1.Controls.Add(this.num_Index);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btn_ApplyCondition);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_Expected);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_Delimiter);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 458);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(436, 276);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Điều kiện gửi tiếp";
            // 
            // checkBox_IsSignalOnly
            // 
            this.checkBox_IsSignalOnly.AutoSize = true;
            this.checkBox_IsSignalOnly.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_IsSignalOnly.Location = new System.Drawing.Point(11, 187);
            this.checkBox_IsSignalOnly.Name = "checkBox_IsSignalOnly";
            this.checkBox_IsSignalOnly.Size = new System.Drawing.Size(282, 31);
            this.checkBox_IsSignalOnly.TabIndex = 4;
            this.checkBox_IsSignalOnly.Text = "Chỉ cần nhận được tín hiệu";
            this.checkBox_IsSignalOnly.UseVisualStyleBackColor = true;
            // 
            // num_Index
            // 
            this.num_Index.Location = new System.Drawing.Point(299, 94);
            this.num_Index.Name = "num_Index";
            this.num_Index.Size = new System.Drawing.Size(120, 33);
            this.num_Index.TabIndex = 2;
            this.num_Index.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 93);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 30);
            this.label5.TabIndex = 1;
            this.label5.Text = "Dữ liệu thứ:";
            // 
            // btn_ApplyCondition
            // 
            this.btn_ApplyCondition.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ApplyCondition.Location = new System.Drawing.Point(6, 231);
            this.btn_ApplyCondition.Name = "btn_ApplyCondition";
            this.btn_ApplyCondition.Size = new System.Drawing.Size(151, 39);
            this.btn_ApplyCondition.TabIndex = 3;
            this.btn_ApplyCondition.Text = "Áp dụng";
            this.btn_ApplyCondition.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 144);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 30);
            this.label6.TabIndex = 1;
            this.label6.Text = "Giá trị";
            // 
            // txt_Expected
            // 
            this.txt_Expected.Location = new System.Drawing.Point(299, 144);
            this.txt_Expected.Name = "txt_Expected";
            this.txt_Expected.Size = new System.Drawing.Size(120, 33);
            this.txt_Expected.TabIndex = 2;
            this.txt_Expected.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.listBox_HistorySendRecv);
            this.groupBox2.Controls.Add(this.btn_Clear);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(493, 108);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(686, 706);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Lịch sử truyền thông";
            // 
            // listBox_HistorySendRecv
            // 
            this.listBox_HistorySendRecv.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_HistorySendRecv.FormattingEnabled = true;
            this.listBox_HistorySendRecv.ItemHeight = 22;
            this.listBox_HistorySendRecv.Location = new System.Drawing.Point(6, 57);
            this.listBox_HistorySendRecv.Name = "listBox_HistorySendRecv";
            this.listBox_HistorySendRecv.Size = new System.Drawing.Size(663, 576);
            this.listBox_HistorySendRecv.TabIndex = 0;
            // 
            // btn_Clear
            // 
            this.btn_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_Clear.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Clear.Location = new System.Drawing.Point(6, 642);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(212, 58);
            this.btn_Clear.TabIndex = 3;
            this.btn_Clear.Text = "Clear lịch sử";
            this.btn_Clear.UseVisualStyleBackColor = false;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.groupBox3.Controls.Add(this.btn_SelectTxtFile);
            this.groupBox3.Controls.Add(this.btn_DisableAuto);
            this.groupBox3.Controls.Add(this.btn_EnableAuto);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.txt_FilePath);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(12, 235);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(436, 217);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Chế độ auto gửi";
            // 
            // btn_SelectTxtFile
            // 
            this.btn_SelectTxtFile.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_SelectTxtFile.Location = new System.Drawing.Point(289, 107);
            this.btn_SelectTxtFile.Name = "btn_SelectTxtFile";
            this.btn_SelectTxtFile.Size = new System.Drawing.Size(141, 36);
            this.btn_SelectTxtFile.TabIndex = 4;
            this.btn_SelectTxtFile.Text = "Chọn file";
            this.btn_SelectTxtFile.UseVisualStyleBackColor = true;
            this.btn_SelectTxtFile.Click += new System.EventHandler(this.btn_SelectTxtFile_Click);
            // 
            // btn_DisableAuto
            // 
            this.btn_DisableAuto.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_DisableAuto.Location = new System.Drawing.Point(289, 165);
            this.btn_DisableAuto.Name = "btn_DisableAuto";
            this.btn_DisableAuto.Size = new System.Drawing.Size(141, 45);
            this.btn_DisableAuto.TabIndex = 3;
            this.btn_DisableAuto.Text = "Tắt auto";
            this.btn_DisableAuto.UseVisualStyleBackColor = true;
            this.btn_DisableAuto.Click += new System.EventHandler(this.btn_DisableAuto_Click);
            // 
            // btn_EnableAuto
            // 
            this.btn_EnableAuto.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_EnableAuto.Location = new System.Drawing.Point(6, 165);
            this.btn_EnableAuto.Name = "btn_EnableAuto";
            this.btn_EnableAuto.Size = new System.Drawing.Size(141, 45);
            this.btn_EnableAuto.TabIndex = 3;
            this.btn_EnableAuto.Text = "Bật auto";
            this.btn_EnableAuto.UseVisualStyleBackColor = true;
            this.btn_EnableAuto.Click += new System.EventHandler(this.btn_EnableAuto_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(176, 30);
            this.label3.TabIndex = 1;
            this.label3.Text = "Đường dẫn file";
            // 
            // txt_FilePath
            // 
            this.txt_FilePath.Location = new System.Drawing.Point(11, 56);
            this.txt_FilePath.Name = "txt_FilePath";
            this.txt_FilePath.Size = new System.Drawing.Size(419, 34);
            this.txt_FilePath.TabIndex = 2;
            // 
            // btn_STOP
            // 
            this.btn_STOP.BackColor = System.Drawing.Color.Red;
            this.btn_STOP.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_STOP.ForeColor = System.Drawing.Color.Black;
            this.btn_STOP.Location = new System.Drawing.Point(248, 740);
            this.btn_STOP.Name = "btn_STOP";
            this.btn_STOP.Size = new System.Drawing.Size(200, 87);
            this.btn_STOP.TabIndex = 0;
            this.btn_STOP.Text = "STOP";
            this.btn_STOP.UseVisualStyleBackColor = false;
            this.btn_STOP.Click += new System.EventHandler(this.btn_STOP_Click);
            // 
            // btn_ManualSend
            // 
            this.btn_ManualSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btn_ManualSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ManualSend.Location = new System.Drawing.Point(369, 172);
            this.btn_ManualSend.Name = "btn_ManualSend";
            this.btn_ManualSend.Size = new System.Drawing.Size(118, 44);
            this.btn_ManualSend.TabIndex = 10;
            this.btn_ManualSend.Text = "Gửi";
            this.btn_ManualSend.UseVisualStyleBackColor = false;
            this.btn_ManualSend.Click += new System.EventHandler(this.btn_ManualSend_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 30);
            this.label1.TabIndex = 8;
            this.label1.Text = "Gửi thủ công";
            // 
            // txt_Cmd
            // 
            this.txt_Cmd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Cmd.Location = new System.Drawing.Point(194, 139);
            this.txt_Cmd.Name = "txt_Cmd";
            this.txt_Cmd.Size = new System.Drawing.Size(293, 27);
            this.txt_Cmd.TabIndex = 9;
            // 
            // btn_StartConnection
            // 
            this.btn_StartConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btn_StartConnection.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_StartConnection.Location = new System.Drawing.Point(499, 28);
            this.btn_StartConnection.Name = "btn_StartConnection";
            this.btn_StartConnection.Size = new System.Drawing.Size(212, 47);
            this.btn_StartConnection.TabIndex = 13;
            this.btn_StartConnection.Text = "Khởi tạo kết nối";
            this.btn_StartConnection.UseVisualStyleBackColor = false;
            this.btn_StartConnection.Click += new System.EventHandler(this.btn_startConnect_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(13, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 30);
            this.label2.TabIndex = 11;
            this.label2.Text = "IP";
            // 
            // txt_IP
            // 
            this.txt_IP.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_IP.Location = new System.Drawing.Point(53, 33);
            this.txt_IP.Name = "txt_IP";
            this.txt_IP.Size = new System.Drawing.Size(191, 30);
            this.txt_IP.TabIndex = 12;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(950, 34);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(221, 37);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "Trạng thái: No";
            // 
            // txt_Port
            // 
            this.txt_Port.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Port.Location = new System.Drawing.Point(369, 33);
            this.txt_Port.Name = "txt_Port";
            this.txt_Port.Size = new System.Drawing.Size(124, 30);
            this.txt_Port.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(279, 36);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 30);
            this.label8.TabIndex = 11;
            this.label8.Text = "PORT";
            // 
            // btn_CloseConnection
            // 
            this.btn_CloseConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btn_CloseConnection.Font = new System.Drawing.Font("Microsoft YaHei", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CloseConnection.Location = new System.Drawing.Point(732, 28);
            this.btn_CloseConnection.Name = "btn_CloseConnection";
            this.btn_CloseConnection.Size = new System.Drawing.Size(212, 47);
            this.btn_CloseConnection.TabIndex = 15;
            this.btn_CloseConnection.Text = "Ngắt kết nối";
            this.btn_CloseConnection.UseVisualStyleBackColor = false;
            this.btn_CloseConnection.Click += new System.EventHandler(this.btn_CloseConnection_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(829, 830);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(335, 19);
            this.label7.TabIndex = 16;
            this.label7.Text = "Author: Nguyễn Công Tùng - LUCIAN - 阮公松";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1191, 859);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btn_CloseConnection);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btn_StartConnection);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_Port);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_IP);
            this.Controls.Add(this.btn_ManualSend);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Cmd);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_STOP);
            this.Controls.Add(this.btn_RUN);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TCP Software";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_Index)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_RUN;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_Delimiter;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown num_Index;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_ApplyCondition;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_Expected;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox listBox_HistorySendRecv;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_EnableAuto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_FilePath;
        private System.Windows.Forms.Button btn_DisableAuto;
        private System.Windows.Forms.Button btn_ManualSend;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_Cmd;
        private System.Windows.Forms.Button btn_STOP;
        private System.Windows.Forms.Button btn_StartConnection;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_IP;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txt_Port;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btn_CloseConnection;
        private System.Windows.Forms.CheckBox checkBox_IsSignalOnly;
        private System.Windows.Forms.Button btn_SelectTxtFile;
        private System.Windows.Forms.Label label7;
    }
}

