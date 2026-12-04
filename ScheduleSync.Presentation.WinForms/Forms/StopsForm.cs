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
            using (StopEditDialog dialog = new StopEditDialog())
            {
                dialog.StopId = stop.StopId;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.RefreshStops();
                    return true;
                }
            }
            return false;
        }

        private void RefreshStops()
        {
//            this.stopBindingSource.DataSource = null;
            var stops = _ctx.Stops.AsNoTracking().ToList();
            this.stopBindingSource.DataSource = stops;
        }

        private void StopsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.RefreshStops();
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
