
namespace Fast_Ping_Subnet24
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
            this.pnl_Top = new System.Windows.Forms.Panel();
            this.btn_Ping = new System.Windows.Forms.Button();
            this.txt_To = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_From = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_NetWork = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.LV_results = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColDummy = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chk_HostName = new System.Windows.Forms.CheckBox();
            this.chk_HideUnreachables = new System.Windows.Forms.CheckBox();
            this.pnl_Top.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Top
            // 
            this.pnl_Top.Controls.Add(this.chk_HideUnreachables);
            this.pnl_Top.Controls.Add(this.chk_HostName);
            this.pnl_Top.Controls.Add(this.btn_Ping);
            this.pnl_Top.Controls.Add(this.txt_To);
            this.pnl_Top.Controls.Add(this.label3);
            this.pnl_Top.Controls.Add(this.txt_From);
            this.pnl_Top.Controls.Add(this.label2);
            this.pnl_Top.Controls.Add(this.txt_NetWork);
            this.pnl_Top.Controls.Add(this.label1);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(800, 100);
            this.pnl_Top.TabIndex = 0;
            // 
            // btn_Ping
            // 
            this.btn_Ping.Location = new System.Drawing.Point(452, 5);
            this.btn_Ping.Name = "btn_Ping";
            this.btn_Ping.Size = new System.Drawing.Size(75, 36);
            this.btn_Ping.TabIndex = 6;
            this.btn_Ping.Text = "Ping Addresses";
            this.btn_Ping.UseVisualStyleBackColor = true;
            this.btn_Ping.Click += new System.EventHandler(this.btn_Ping_Click);
            // 
            // txt_To
            // 
            this.txt_To.Location = new System.Drawing.Point(358, 14);
            this.txt_To.MaxLength = 3;
            this.txt_To.Name = "txt_To";
            this.txt_To.Size = new System.Drawing.Size(50, 20);
            this.txt_To.TabIndex = 5;
            this.txt_To.Text = "255";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(315, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(16, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "to";
            // 
            // txt_From
            // 
            this.txt_From.Location = new System.Drawing.Point(242, 14);
            this.txt_From.MaxLength = 3;
            this.txt_From.Name = "txt_From";
            this.txt_From.Size = new System.Drawing.Size(50, 20);
            this.txt_From.TabIndex = 3;
            this.txt_From.Text = "1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(199, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "from";
            // 
            // txt_NetWork
            // 
            this.txt_NetWork.Location = new System.Drawing.Point(80, 12);
            this.txt_NetWork.Name = "txt_NetWork";
            this.txt_NetWork.Size = new System.Drawing.Size(100, 20);
            this.txt_NetWork.TabIndex = 1;
            this.txt_NetWork.Text = "192.168.2";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "NetWork";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // LV_results
            // 
            this.LV_results.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.ColDummy});
            this.LV_results.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LV_results.FullRowSelect = true;
            this.LV_results.HideSelection = false;
            this.LV_results.Location = new System.Drawing.Point(0, 100);
            this.LV_results.Name = "LV_results";
            this.LV_results.Size = new System.Drawing.Size(800, 328);
            this.LV_results.TabIndex = 2;
            this.LV_results.UseCompatibleStateImageBehavior = false;
            this.LV_results.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "IP";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Reachable";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Hostname";
            // 
            // ColDummy
            // 
            this.ColDummy.Text = "";
            this.ColDummy.Width = 0;
            // 
            // chk_HostName
            // 
            this.chk_HostName.AutoSize = true;
            this.chk_HostName.Location = new System.Drawing.Point(21, 66);
            this.chk_HostName.Name = "chk_HostName";
            this.chk_HostName.Size = new System.Drawing.Size(167, 17);
            this.chk_HostName.TabIndex = 7;
            this.chk_HostName.Text = "Check Hostname on Success";
            this.chk_HostName.UseVisualStyleBackColor = true;
            // 
            // chk_HideUnreachables
            // 
            this.chk_HideUnreachables.AutoSize = true;
            this.chk_HideUnreachables.Checked = true;
            this.chk_HideUnreachables.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_HideUnreachables.Location = new System.Drawing.Point(220, 66);
            this.chk_HideUnreachables.Name = "chk_HideUnreachables";
            this.chk_HideUnreachables.Size = new System.Drawing.Size(138, 17);
            this.chk_HideUnreachables.TabIndex = 8;
            this.chk_HideUnreachables.Text = "Hide unreachable hosts";
            this.chk_HideUnreachables.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LV_results);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pnl_Top);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Top;
        private System.Windows.Forms.Button btn_Ping;
        private System.Windows.Forms.TextBox txt_To;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_From;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_NetWork;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ListView LV_results;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader ColDummy;
        private System.Windows.Forms.CheckBox chk_HostName;
        private System.Windows.Forms.CheckBox chk_HideUnreachables;
    }
}

