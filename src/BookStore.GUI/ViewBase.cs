using System.Drawing;
using System.Windows.Forms;
using BookStore.BLL;

namespace BookStore.GUI
{
    public abstract class ViewBase : UserControl
    {
        protected readonly AppServices App;

        protected ViewBase(AppServices app)
        {
            App = app;
            Dock = DockStyle.Fill;
            BackColor = SystemColors.Control;
            Padding = new Padding(12);
        }

        public abstract void Reload();
    }
}
