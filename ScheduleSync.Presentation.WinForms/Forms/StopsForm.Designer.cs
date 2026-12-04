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
            this.stopBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stopIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopLatitudeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopLongitudeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopGroupIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.updatedAtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stopGroupDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopBindingSource)).BeginInit();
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
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(776, 298);
            this.dataGridView1.TabIndex = 0;
            // 
            // stopBindingSource
            // 
            this.stopBindingSource.DataSource = typeof(ScheduleSync.Infrastructure.Persistence.Stop);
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
            // StopsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "StopsForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.StopsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stopBindingSource)).EndInit();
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
    }
}