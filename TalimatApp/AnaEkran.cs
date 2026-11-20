namespace TalimatApp
{
    public partial class AnaEkran : Form
    {
        private readonly TalimatDal _talimatDal = new TalimatDal();

        public AnaEkran()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            using var admin = new AdminEkran();
            admin.ShowDialog();
        }

        private void btnSorgu_Click(object sender, EventArgs e)
        {
            var abone = AboneBul();
            if (abone == null) return;

            MessageBox.Show(
                $"{abone.Name} (Abone No: {abone.AboneNo}, Kurum: {abone.KurumKodu})\n" +
                $"Fatura: {(abone.Fatura ? "var" : "yok")}\n" +
                $"Talimat: {(abone.Talimat ? "var" : "yok")}");
        }

        private void btnTalimatEkle_Click(object sender, EventArgs e) => TalimatDegistir(true);

        private void btnTalimatKaldır_Click(object sender, EventArgs e) => TalimatDegistir(false);

        private void TalimatDegistir(bool talimatVar)
        {
            var abone = AboneBul();
            if (abone == null) return;

            if (abone.Talimat == talimatVar)
            {
                MessageBox.Show(talimatVar ? "Bu abonede talimat zaten var." : "Bu abonede talimat zaten yok.");
                return;
            }

            try
            {
                abone.Talimat = talimatVar;
                _talimatDal.Update(abone);
                MessageBox.Show(talimatVar ? "Talimat eklendi." : "Talimat kaldırıldı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem hatası: " + ex.Message);
            }
        }

        private Abone? AboneBul()
        {
            if (!int.TryParse(tbxAboneNo.Text, out var aboneNo))
            {
                MessageBox.Show("Geçerli bir abone numarası girin.");
                return null;
            }

            try
            {
                var abone = _talimatDal.GetById(aboneNo);
                if (abone == null) MessageBox.Show("Bu numarada abone bulunamadı.");
                return abone;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorgu hatası: " + ex.Message);
                return null;
            }
        }
    }
}
