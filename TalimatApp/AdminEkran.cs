namespace TalimatApp
{
    public partial class AdminEkran : Form
    {
        private readonly TalimatDal _talimatDal = new TalimatDal();

        public AdminEkran()
        {
            InitializeComponent();
        }

        private void AdminEkran_Load(object sender, EventArgs e)
        {
            LoadAbone();
        }

        private void LoadAbone()
        {
            dgwAbones.DataSource = _talimatDal.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadForm(out var abone)) return;

            try
            {
                _talimatDal.Add(abone);
                LoadAbone();
                MessageBox.Show("Abone eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var secili = SeciliAbone();
            if (secili == null)
            {
                MessageBox.Show("Güncellenecek aboneyi listeden seçin.");
                return;
            }
            if (!TryReadForm(out var abone)) return;

            abone.AboneNo = secili.AboneNo;
            try
            {
                _talimatDal.Update(abone);
                LoadAbone();
                MessageBox.Show("Abone güncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var secili = SeciliAbone();
            if (secili == null)
            {
                MessageBox.Show("Silinecek aboneyi listeden seçin.");
                return;
            }

            try
            {
                _talimatDal.Delete(secili.AboneNo);
                LoadAbone();
                MessageBox.Show("Abone silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

        private void dgwAbones_CurrentCellChanged(object sender, EventArgs e)
        {
            var secili = SeciliAbone();
            if (secili == null) return;

            tbxAboneNo.Text = secili.AboneNo.ToString();
            tbxName.Text = secili.Name;
            tbxKurumKodu.Text = secili.KurumKodu.ToString();
            cbFatura.Checked = secili.Fatura;
            cbTalimat.Checked = secili.Talimat;
        }

        private Abone? SeciliAbone()
        {
            return dgwAbones.CurrentRow?.DataBoundItem as Abone;
        }

        private bool TryReadForm(out Abone abone)
        {
            abone = new Abone();

            if (string.IsNullOrWhiteSpace(tbxName.Text))
            {
                MessageBox.Show("İsim boş olamaz.");
                return false;
            }
            if (!int.TryParse(tbxKurumKodu.Text, out var kurumKodu))
            {
                MessageBox.Show("Kurum kodu sayı olmalı.");
                return false;
            }

            abone.Name = tbxName.Text.Trim();
            abone.KurumKodu = kurumKodu;
            abone.Fatura = cbFatura.Checked;
            abone.Talimat = cbTalimat.Checked;
            return true;
        }
    }
}
