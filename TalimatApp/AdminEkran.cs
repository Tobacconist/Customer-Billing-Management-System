using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace TalimatApp
{
    public partial class AdminEkran : Form
    {
        
        TalimatDal _talimatDal = new TalimatDal();

        public AdminEkran()
        {
            InitializeComponent();
        }

        // Form Yüklendiğinde Çalışır
        private void AdminEkran_Load(object sender, EventArgs e)
        {
            LoadAbone();
        }

        // Listeyi Yenileme Metodu
        private void LoadAbone()
        {
            dgwAbones.DataSource = _talimatDal.GetAll();
        }

        // EKLEME BUTONU (Add)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _talimatDal.Add(new Abone
                {
                    Name = tbxName.Text,
                    KurumKodu = Convert.ToInt32(tbxKurumKodu.Text),
                    Fatura = cbFatura.Checked,
                    Talimat = cbTalimat.Checked
                });
                LoadAbone(); // Listeyi güncelle
                MessageBox.Show("Abone başarıyla eklendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        // GÜNCELLEME BUTONU (Update)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                _talimatDal.Update(new Abone
                {
                    
                    AboneNo = Convert.ToInt32(dgwAbones.CurrentRow.Cells[0].Value),
                    Name = tbxName.Text,
                    KurumKodu = Convert.ToInt32(tbxKurumKodu.Text),
                    Fatura = cbFatura.Checked,
                    Talimat = cbTalimat.Checked
                });
                LoadAbone();
                MessageBox.Show("Abone güncellendi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message);
            }
        }

        // SİLME BUTONU (Delete)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
               
                int id = Convert.ToInt32(dgwAbones.CurrentRow.Cells[0].Value);

                _talimatDal.Delete(new Abone { AboneNo = id });

                LoadAbone();
                MessageBox.Show("Abone silindi!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message);
            }
        }

       
        private void dgwAbones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                tbxName.Text = dgwAbones.CurrentRow.Cells[1].Value.ToString();
                tbxKurumKodu.Text = dgwAbones.CurrentRow.Cells[2].Value.ToString();

               
                cbFatura.Checked = Convert.ToBoolean(dgwAbones.CurrentRow.Cells[3].Value);
                cbTalimat.Checked = Convert.ToBoolean(dgwAbones.CurrentRow.Cells[4].Value);
            }
            catch
            {
                
            }
            try
            {
               
                int secilen = dgwAbones.SelectedCells[0].RowIndex;

             
                tbxName.Text = dgwAbones.Rows[secilen].Cells[1].Value.ToString();
                tbxKurumKodu.Text = dgwAbones.Rows[secilen].Cells[2].Value.ToString();

               
                cbFatura.Checked = Convert.ToBoolean(dgwAbones.Rows[secilen].Cells[3].Value);
                cbTalimat.Checked = Convert.ToBoolean(dgwAbones.Rows[secilen].Cells[4].Value);

                
            }
            catch (Exception)
            {
                
            }
        }


    } 
}
