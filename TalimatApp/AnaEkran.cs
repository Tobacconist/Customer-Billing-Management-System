namespace TalimatApp
{
    public partial class AnaEkran : Form
    {
        public AnaEkran()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            AdminEkran admin = new AdminEkran();
            admin.ShowDialog(); 
        }

        private void btnTalimatEkle_Click(object sender, EventArgs e)
        {
            TalimatEkle ekle = new TalimatEkle();
            ekle.ShowDialog();
        }
    }
}
