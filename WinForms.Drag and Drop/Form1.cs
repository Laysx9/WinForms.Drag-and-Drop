namespace WinForms.Drag_and_Drop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtSource_MouseDown(object sender, MouseEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSource.Text))
            {
                txtSource.DoDragDrop(txtSource.Text, DragDropEffects.Copy);
            }
        }

        private void lblTarget_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void lblTarget_DragDrop(object sender, DragEventArgs e)
        {
            lblTarget.Text = e.Data.GetData(DataFormats.Text).ToString();
        }

        bool dragging = false;
        Point startPoint;
        private void btnMove_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            startPoint = e.Location;
        }

        private void btnMove_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                btnMove.Left += e.X - startPoint.X;
                btnMove.Top += e.Y - startPoint.Y;
            }
        }

        private void btnMove_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
    }
}
