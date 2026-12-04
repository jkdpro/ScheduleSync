using ScheduleSync.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ScheduleSync.Presentation.WinForms.Forms
{

    public partial class StopEditDialog : Form
    {
        ScheduleSyncDbContext ctx = new ScheduleSyncDbContext();
        public int? StopId { set; get; } = null;

        public StopEditDialog()
        {
            InitializeComponent();
        }

        private void StopEditDialog_Load(object sender, EventArgs e)
        {
            try
            {
                if (StopId.HasValue)
                {
                    Stop stop = ctx.Stops.FirstOrDefault(s => s.StopId == StopId.Value);
                    if (stop != null)
                    {
                        this.bindingSource1.DataSource = stop;
                    }
                }
            }            
            catch (Exception ex)
            {
                Misc.AppHelper.HandleException(ex);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ctx.SaveChanges();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Misc.AppHelper.HandleException(ex);
            }
        }
    }
}
