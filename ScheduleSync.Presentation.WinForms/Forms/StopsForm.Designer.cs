namespace ScheduleSync.Presentation.WinForms.Forms
{
    partial class StopsForm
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.stopIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopLatitudeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopLongitudeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopGroupIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.updatedAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopGroupDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.stopIdDataGridViewTextBoxColumn,
            this.stopCodeDataGridViewTextBoxColumn,
            this.stopNameDataGridViewTextBoxColumn,
            this.stopLatitudeDataGridViewTextBoxColumn,
            this.stopLongitudeDataGridViewTextBoxColumn,
            this.stopGroupIdDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.updatedAtDataGridViewTextBoxColumn,
            this.stopGroupDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.stopBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(902, 459);
            this.dataGridView1.TabIndex = 0;
            // 
            // stopIdDataGridViewTextBoxColumn
            // 
            this.stopIdDataGridViewTextBoxColumn.DataPropertyName = "StopId";
            this.stopIdDataGridViewTextBoxColumn.HeaderText = "StopId";
            this.stopIdDataGridViewTextBoxColumn.Name = "stopIdDataGridViewTextBoxColumn";
            // 
            // stopCodeDataGridViewTextBoxColumn
            // 
            this.stopCodeDataGridViewTextBoxColumn.DataPropertyName = "StopCode";
            this.stopCodeDataGridViewTextBoxColumn.HeaderText = "StopCode";
            this.stopCodeDataGridViewTextBoxColumn.Name = "stopCodeDataGridViewTextBoxColumn";
            // 
            // stopNameDataGridViewTextBoxColumn
            // 
            this.stopNameDataGridViewTextBoxColumn.DataPropertyName = "StopName";
            this.stopNameDataGridViewTextBoxColumn.HeaderText = "StopName";
            this.stopNameDataGridViewTextBoxColumn.Name = "stopNameDataGridViewTextBoxColumn";
            // 
            // stopLatitudeDataGridViewTextBoxColumn
            // 
            this.stopLatitudeDataGridViewTextBoxColumn.DataPropertyName = "StopLatitude";
            this.stopLatitudeDataGridViewTextBoxColumn.HeaderText = "StopLatitude";
            this.stopLatitudeDataGridViewTextBoxColumn.Name = "stopLatitudeDataGridViewTextBoxColumn";
            // 
            // stopLongitudeDataGridViewTextBoxColumn
            // 
            this.stopLongitudeDataGridViewTextBoxColumn.DataPropertyName = "StopLongitude";
            this.stopLongitudeDataGridViewTextBoxColumn.HeaderText = "StopLongitude";
            this.stopLongitudeDataGridViewTextBoxColumn.Name = "stopLongitudeDataGridViewTextBoxColumn";
            // 
            // stopGroupIdDataGridViewTextBoxColumn
            // 
            this.stopGroupIdDataGridViewTextBoxColumn.DataPropertyName = "StopGroupId";
            this.stopGroupIdDataGridViewTextBoxColumn.HeaderText = "StopGroupId";
            this.stopGroupIdDataGridViewTextBoxColumn.Name = "stopGroupIdDataGridViewTextBoxColumn";
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            // 
            // updatedAtDataGridViewTextBoxColumn
            // 
            this.updatedAtDataGridViewTextBoxColumn.DataPropertyName = "UpdatedAt";
            this.updatedAtDataGridViewTextBoxColumn.HeaderText = "UpdatedAt";
            this.updatedAtDataGridViewTextBoxColumn.Name = "updatedAtDataGridViewTextBoxColumn";
            // 
            // stopGroupDataGridViewTextBoxColumn
            // 
            this.stopGroupDataGridViewTextBoxColumn.DataPropertyName = "StopGroup";
            this.stopGroupDataGridViewTextBoxColumn.HeaderText = "StopGroup";
            this.stopGroupDataGridViewTextBoxColumn.Name = "stopGroupDataGridViewTextBoxColumn";
            // 
            // stopBindingSource
            // 
            this.stopBindingSource.DataSource = typeof(ScheduleSync.Infrastructure.Persistence.Stop);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 459);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(902, 100);
            this.panel1.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.stopBindingSource, "StopName", true));
            this.textBox1.Location = new System.Drawing.Point(141, 13);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 0;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.textBox1.Validating += new System.ComponentModel.CancelEventHandler(this.textBox1_Validating);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(141, 49);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "label2";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // StopsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(902, 559);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "StopsForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.StopsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopLatitudeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopLongitudeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopGroupIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn updatedAtDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stopGroupDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource stopBindingSource;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}