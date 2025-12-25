using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Eczane_Otomasyon
{
    public partial class Form_Hasta: Form
    {
        public Form_Hasta()
        {
            InitializeComponent();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = false;
            this.ClientSize = new System.Drawing.Size(1200, 700); 
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.dataGridView1.CellClick += new DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            YukleVeriler();
        }

        private void YukleVeriler()
        {
            try
            {
                this.AutoScaleMode = AutoScaleMode.Font;
                this.AutoSize = false;

                LoadIlaclar();
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata: " + ex.Message);
            }
        }

        private void btn_listele_Click(object sender, EventArgs e)
        {
            Listele();

        }

        private void LoadIlaclar()
        {
            try
            {
                using (IlacDbContext db = new IlacDbContext())
                {
                    var ilaclar = db.Ilacs
                        .Select(i => new
                        {
                            i.ilac_id,
                            i.ilac_adı
                        })
                    .ToList();

                    combo_ilac2.DataSource = ilaclar;
                    combo_ilac2.DisplayMember = "ilac_adı";
                    combo_ilac2.ValueMember = "ilac_id";
                    combo_ilac2.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlaçlar yüklenirken hata: " + ex.Message);
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_adSoyad.Text))
                {
                    MessageBox.Show("Hasta adı-soyadı boş bırakılamaz!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt_telefonNo.Text))
                {
                    MessageBox.Show("Telefon numarası boş bırakılamaz!");
                    return;
                }

                if (combo_ilac2.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen bir ilaç seçin!");
                    return;
                }

                int selectedIlacID = (int)combo_ilac2.SelectedValue;

                using (IlacDbContext db = new IlacDbContext())
                {
                    var yeniHasta = new Hasta
                    {
                        hasta_AdıSoyadı = txt_adSoyad.Text.Trim(),
                        hasta_telefonNo = txt_telefonNo.Text.Trim(),
                        Ilac_id = selectedIlacID
                    };
                    db.Hastas.Add(yeniHasta);
                    db.SaveChanges();

                    MessageBox.Show("Hasta başarıyla eklendi!");
                    Temizle();
                    Listele();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası: " + ex.Message + "\n\nDetay: " +
                    (ex.InnerException?.Message ?? "Yok"));
            }
        }
        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silmek için bir hasta seçin!");
                    return;
                }

                var result = MessageBox.Show(
                    "Seçili hastayı silmek istediğinize emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int hastaID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["HastaID"].Value);

                    using (IlacDbContext db = new IlacDbContext())
                    {
                        var hasta = db.Hastas.Find(hastaID);
                        if (hasta != null)
                        {
                            db.Hastas.Remove(hasta);
                            db.SaveChanges();

                            MessageBox.Show("Hasta başarıyla silindi!");
                            Temizle();
                            Listele();
                        }
                        else
                        {
                            MessageBox.Show("Hasta bulunamadı!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası: " + ex.Message + "\n\nDetay: " +
                    (ex.InnerException?.Message ?? "Yok"));
            }
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen güncellemek için bir hasta seçin!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt_adSoyad.Text))
                {
                    MessageBox.Show("Hasta adı-soyadı boş bırakılamaz!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt_telefonNo.Text))
                {
                    MessageBox.Show("Telefon numarası boş bırakılamaz!");
                    return;
                }

                if (combo_ilac2.SelectedValue== null)
                {
                    MessageBox.Show("Lütfen bir ilaç seçin!");
                    return;
                }

                int hastaID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["HastaID"].Value);
                int selectedIlacID = (int)combo_ilac2.SelectedValue;


                using (IlacDbContext db = new IlacDbContext())
                {
                    var hasta = db.Hastas.Find(hastaID);
                    if (hasta != null)
                    {
                        hasta.hasta_AdıSoyadı = txt_adSoyad.Text.Trim();
                        hasta.hasta_telefonNo = txt_telefonNo.Text.Trim();
                        hasta.Ilac_id = selectedIlacID;
                      

                        db.SaveChanges();

                        MessageBox.Show("Hasta başarıyla güncellendi!");
                        Temizle();
                        Listele();
                    }
                    else
                    {
                        MessageBox.Show("Hasta bulunamadı!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message + "\n\nDetay: " +
                    (ex.InnerException?.Message ?? "Yok"));
            }
        }

        private void Form_Hasta_Load(object sender, EventArgs e)
        {
            try
            {                
                this.AutoScaleMode = AutoScaleMode.Font;
                this.AutoSize = false;
                LoadIlaclar();            
                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Form_Hasta_Load Hatası: " + ex.Message);
            }
        }
        private void IlacComboBoxDoldur()
        {
            try
            {
                using (IlacDbContext db = new IlacDbContext())
                {
                    var ilaclar = db.Ilacs.ToList();
                    combo_ilac2.DataSource = ilaclar;
                    combo_ilac2.DisplayMember = "ilac_adı";
                    combo_ilac2.ValueMember = "ilac_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlaç listesi yüklenemedi: " + ex.Message);
            }
        }
        private void Listele()
        {
            try
            {
                using (IlacDbContext db = new IlacDbContext())
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.Rows.Clear();

                    var hastalar = db.Hastas.ToList();

                    DataTable dt = new DataTable();
                    dt.Columns.Add("HastaID");
                    dt.Columns.Add("AdıSoyadı");
                    dt.Columns.Add("Telefon");
                    dt.Columns.Add("İlaçAdı");

                    foreach (var h in hastalar)
                    {
                        string ilacAdi = "Yok";

                        if (h.Ilac_id.HasValue)
                        {
                            var ilac = db.Ilacs.Find(h.Ilac_id.Value);
                            if (ilac != null)
                            {
                                ilacAdi = ilac.ilac_adı;
                            }
                        }

                        dt.Rows.Add(
                            h.hasta_id,
                            h.hasta_AdıSoyadı,
                            h.hasta_telefonNo,
                            ilacAdi
                        );
                    }                   
                    dataGridView1.DataSource = dt;

                    dataGridView1.Columns["HastaID"].HeaderText = "Hasta ID";
                    dataGridView1.Columns["AdıSoyadı"].HeaderText = "Adı Soyadı";
                    dataGridView1.Columns["Telefon"].HeaderText = "Telefon";
                    dataGridView1.Columns["İlaçAdı"].HeaderText = "İlaç Adı";

                    dataGridView1.Columns["HastaID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    txt_adSoyad.Text = row.Cells["AdıSoyadı"].Value?.ToString() ?? "";
                    txt_telefonNo.Text = row.Cells["Telefon"].Value?.ToString() ?? "";                   
                    string ilacAdi = "";

                    if (dataGridView1.Columns.Contains("İlaçAdı"))
                    {
                        ilacAdi = row.Cells["İlaçAdı"].Value?.ToString();
                    }
                    else if (dataGridView1.Columns.Contains("İlaç Adı"))
                    {
                        ilacAdi = row.Cells["İlaç Adı"].Value?.ToString();
                    }
                    if (!string.IsNullOrEmpty(ilacAdi) && ilacAdi != "Yok")
                    {
                        using (IlacDbContext db = new IlacDbContext())
                        {
                            var ilac = db.Ilacs.FirstOrDefault(i => i.ilac_adı == ilacAdi);
                            if (ilac != null)
                            {
                                combo_ilac2.SelectedValue = ilac.ilac_id;
                            }
                            else
                            {
                                combo_ilac2.SelectedIndex = -1;
                            }
                        }
                    }
                    else
                    {
                        combo_ilac2.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satır seçme hatası: " + ex.Message);
            }
        }             
        private void Temizle()
        {
            txt_adSoyad.Clear();
            txt_telefonNo.Clear();
            combo_ilac2.SelectedIndex = -1;
        }
        private void btn_ilac2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }
        private void btn_satıs2_Click(object sender, EventArgs e)
        {
            Form_satıs form2_satıs = new Form_satıs();
            this.Hide();
            form2_satıs.ShowDialog();
            this.Close();
        }
    }
}



    

