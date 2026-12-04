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
    public partial class StopsForm : Form
    {
        ScheduleSyncDbContext _ctx = new ScheduleSyncDbContext();

        public StopsForm()
        {
            InitializeComponent();
        }

        private bool ShowStopEditModal(Stop stop)
        {
            return false;
        }

        private void StopsForm_Load(object sender, EventArgs e)
        {
            try
            {
                var stops = _ctx.Stops.AsNoTracking().ToList();
                this.stopBindingSource.DataSource = stops;
            }
            catch (Exception ex)
            {
                Misc.AppHelper.HandleException(ex);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridView grid = sender as DataGridView;
                Stop stop = grid?.CurrentRow?.DataBoundItem as Stop;
                if (stop == null)
                {
                    return;
                }

                this.ShowStopEditModal(stop);
            }
            catch (Exception ex)
            {
                Misc.AppHelper.HandleException(ex);
            }

        }
    }
}
