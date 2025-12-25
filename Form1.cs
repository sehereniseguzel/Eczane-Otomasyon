using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eczane_Otomasyon
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = false;
            this.ClientSize = new System.Drawing.Size(1200, 700); 
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            YukleVeriler();

        }
        private void YukleVeriler()
        {
            try
            {
                this.AutoScaleMode = AutoScaleMode.Font;
                this.AutoSize = false;

                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata: " + ex.Message);
            }
        }
        IlacDbContext db = new IlacDbContext();
        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using (IlacDbContext db = new IlacDbContext())
                {

                    var Ilacs = db.Ilacs.ToList();
                    dataGridView1.DataSource = db.Ilacs.ToList();

                    dataGridView1.Columns["ilac_id"].HeaderText = "İlaç ID";
                    dataGridView1.Columns["ilac_adı"].HeaderText = "İlaç Adı";
                    dataGridView1.Columns["barkod_no"].HeaderText = "İlaç Barkod Numarası";
                    dataGridView1.Columns["fiyat"].HeaderText = "İlaç Fiyatı";

                    dataGridView1.Columns["ilac_id"].Visible = false;

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    if (dataGridView1.Columns.Contains("Satıss"))
                    {
                        dataGridView1.Columns["Satıss"].Visible = false;
                    }
                    if (dataGridView1.Columns.Contains("Hasta"))
                    {
                        dataGridView1.Columns["Hasta"].Visible = false;
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
                using(IlacDbContext db = new IlacDbContext())
                {
                    Ilac newIlac = new Ilac()
                    {
                        ilac_adı = txt_ilaçAdı.Text,
                        barkod_no = txt_barkodNumarası.Text,
                        fiyat = Convert.ToDecimal(txt_fiyat.Text)
                    };
                    db.Ilacs.Add(newIlac);
                    db.SaveChanges();

                    MessageBox.Show("Yeni ilaç eklendi.");
                }
                btn_listele.PerformClick();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                string hata = "DbUpdateException:\n" + dbEx.Message;

                if (dbEx.InnerException != null)
                {
                    hata += "\n\n--- Inner Exception ---\n" + dbEx.InnerException.Message;

                    if (dbEx.InnerException.InnerException != null)
                    {
                        hata += "\n\n--- Inner Inner Exception ---\n" + dbEx.InnerException.InnerException.Message;
                    }
                }

                MessageBox.Show(hata, "DETAYLI HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Genel Hata:\n" + ex.Message + "\n\nStack Trace:\n" + ex.StackTrace);

            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_ilaçAdı.Text = dataGridView1.Rows[e.RowIndex].Cells["ilac_adı"].Value.ToString();
                txt_barkodNumarası.Text = dataGridView1.Rows[e.RowIndex].Cells["barkod_no"].Value.ToString();
                txt_fiyat.Text = dataGridView1.Rows[e.RowIndex].Cells["fiyat"].Value.ToString();
            }               
        }

        private void btn_güncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if(dataGridView1.CurrentRow != null)
                {
                   using(IlacDbContext db = new IlacDbContext())
                   {
                        int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ilac_id"].Value);
                        Ilac ılac = db.Ilacs.Find(selectedId);
                        if (ılac != null)
                        {
                            ılac.ilac_adı = txt_ilaçAdı.Text;
                            ılac.barkod_no = txt_barkodNumarası.Text;
                            ılac.fiyat = Convert.ToDecimal(txt_fiyat.Text);

                            db.SaveChanges();

                            MessageBox.Show("İlaç Güncellendi");
                        }
                    }
                }              
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                            "Silmek İstediğinze Emin Misiniz?",
                            "Silme Onayı",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                if( sonuc == DialogResult.Yes)
                {
                    if(dataGridView1.CurrentRow != null)
                    {
                        using (IlacDbContext db = new IlacDbContext())
                        {
                            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ilac_id"].Value);
                            Ilac ılac = db.Ilacs.Find(selectedId);
                            if (ılac != null)
                            {
                                db.Ilacs.Remove(ılac);
                                db.SaveChanges();

                                MessageBox.Show("İlaç Silindi");
                                btn_listele.PerformClick();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata={ex.Message}");
            }
        }

        private void btn_form_satıs_Click(object sender, EventArgs e)
        {
            Form_satıs form2_satıs = new Form_satıs();
            this.Hide();
            form2_satıs.ShowDialog();
            this.Close();
        }

        private void btn_form_hasta_Click(object sender, EventArgs e)
        {
            Form_Hasta form3_hasta = new Form_Hasta();
            this.Hide();
            form3_hasta.ShowDialog();
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            try
            {
                this.AutoScaleMode = AutoScaleMode.Font;
                this.AutoSize = false;

                btn_listele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Form1_Load Hatası: " + ex.Message);
            }
        }
    }
}
