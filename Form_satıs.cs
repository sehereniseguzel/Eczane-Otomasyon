using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.Entity;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Eczane_Otomasyon
{
    public partial class Form_satıs: Form
    {
        public Form_satıs()
        {
            InitializeComponent();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = false;
            this.ClientSize = new System.Drawing.Size(1200, 700); 
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.dataGridView1.CellClick += new DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            YukleComboBoxlar();
        }

        private void YukleComboBoxlar()
        {
            try
            {
                lbl_1.Visible = false;
                lbl_2.Visible = false;

                this.AutoScaleMode = AutoScaleMode.Font;
                this.AutoSize = false;

                using (IlacDbContext db = new IlacDbContext())
                {
                    var ilaclar = db.Ilacs.ToList();
                    combo_ilaç.DataSource = ilaclar;
                    combo_ilaç.DisplayMember = "ilac_adı";
                    combo_ilaç.ValueMember = "ilac_id";
                    combo_ilaç.SelectedIndex = -1;

                    var hastalar = db.Hastas.ToList();
                    combo_hasta.DataSource = hastalar;
                    combo_hasta.DisplayMember = "hasta_AdıSoyadı";
                    combo_hasta.ValueMember = "hasta_id";
                    combo_hasta.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox yüklenirken hata: " + ex.Message);
            }
        }
        private void btn_listele_Click(object sender, EventArgs e)
        {
            try
            {
                using(IlacDbContext db = new IlacDbContext())
                {
                    var list = db.Satıss
                    .Include(s => s.Hasta)
                    .Include(s => s.Ilac)
                     .Select(s => new
                     {
                         SatisID = s.satıs_id,
                         HastaAdi = s.Hasta.hasta_AdıSoyadı,
                         IlacAdi = s.Ilac.ilac_adı,
                         Adet = s.adet,
                         Fiyat = s.fiyat / 100,
                         ToplamTutar = s.adet * s.fiyat / 100,
                         Tarih = s.tarih
                     })
                    .ToList();

                    dataGridView1.DataSource = list;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.Columns["SatisID"].Visible = false;

                    dataGridView1.Columns["Fiyat"].DefaultCellStyle.Format = "0.00";
                    dataGridView1.Columns["ToplamTutar"].DefaultCellStyle.Format = "0.00";
                    dataGridView1.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");
            }
        }
        private void Form_satıs_Load(object sender, EventArgs e)
        {
            try
            {              
                lbl_1.Visible = false;
                lbl_2.Visible = false;

                this.AutoScaleMode = AutoScaleMode.Font;
                this.AutoSize = false;

                using (IlacDbContext db = new IlacDbContext())
                {
                    var ilaclar = db.Ilacs.ToList();
                 
                    combo_ilaç.DataSource = ilaclar;
                    combo_ilaç.DisplayMember = "ilac_adı";
                    combo_ilaç.ValueMember = "ilac_id";
                    combo_ilaç.SelectedIndex = -1;

                    var hastalar = db.Hastas.ToList();
                    
                    combo_hasta.DataSource = hastalar;
                    combo_hasta.DisplayMember = "hasta_AdıSoyadı";
                    combo_hasta.ValueMember = "hasta_id";
                    combo_hasta.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Form_satıs_Load Hatası: " + ex.Message + "\n\n" + ex.InnerException?.Message);
            }          
        }

        private void btn_ekle_Click(object sender, EventArgs e)
        {
            try
            {
              
                if (combo_ilaç.SelectedValue == null || combo_hasta.SelectedValue == null ||
                    string.IsNullOrWhiteSpace(txt_adet.Text) ||
                    string.IsNullOrWhiteSpace(txt_fiyat.Text) ||
                    string.IsNullOrWhiteSpace(txt_toplamtutar.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun!");
                    return;
                }

                int selectedIlacID = (int)combo_ilaç.SelectedValue;
                int selectedHastaID = (int)combo_hasta.SelectedValue;

                if (!int.TryParse(txt_adet.Text, out int adet))
                {
                    MessageBox.Show("Adet pozitif bir sayı olmalı!");
                    return;
                }              
                string fiyatText = txt_fiyat.Text
                    .Replace("TL", "")
                    .Replace("₺", "")
                    .Replace(" ", "")
                    .Trim();            
                fiyatText = new string(fiyatText.Where(c => char.IsDigit(c) || c == '.').ToArray());

                if (!decimal.TryParse(fiyatText, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal fiyat))
                {
                    MessageBox.Show($"Fiyat formatı hatalı! Okunan değer: '{lbl_fiyat.Text}'");
                    return;
                }
                string toplamText = txt_toplamtutar.Text
                    .Replace("TL", "")
                    .Replace("₺", "")
                    .Replace(".", "")
                    .Replace(",", ".")
                    .Trim();

                toplamText = new string(toplamText.Where(c => char.IsDigit(c) || c == '.').ToArray());

                if (!decimal.TryParse(toplamText, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal toplamTutar))
                {
                    MessageBox.Show($"Toplam tutar formatı hatalı! Okunan değer: '{txt_toplamtutar.Text}'");
                    return;
                }         
                using (IlacDbContext db = new IlacDbContext())
                {
                    var newRecord = new Satıs
                    {
                        ilac_id = selectedIlacID,
                        hasta_id = selectedHastaID,
                        adet = adet,
                        fiyat = fiyat,
                        toplam_tutar = toplamTutar,
                        tarih = dateTimePicker1.Value
                    };

                    db.Satıss.Add(newRecord);
                    db.SaveChanges();

                    MessageBox.Show("Kayıt başarıyla eklendi!");
                    btn_listele.PerformClick();
                }
            }
            catch (Exception ex)
            {
                string detay = ex.Message;
                if (ex.InnerException != null)
                {
                    detay += "\n\nInner Exception: " + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        detay += "\n\nInner Inner Exception: " + ex.InnerException.InnerException.Message;
                    }
                }
                MessageBox.Show(detay, "HATA DETAYI", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sil_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult sonuc = MessageBox.Show(
                    "Silmek İstediğinize Emin Misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    using(IlacDbContext db = new IlacDbContext())
                    {
                        if (dataGridView1.CurrentRow != null)
                        {
                            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["SatisID"].Value);

                            var recordToDelete = db.Satıss.Find(selectedId);

                            if (recordToDelete != null)
                            {
                                db.Satıss.Remove(recordToDelete);
                                db.SaveChanges();

                                MessageBox.Show("Kayıt Başarıyla Silindi.");
                            }
                            else
                            {
                                MessageBox.Show("Kayıt Bulunamadı.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void rd_1_CheckedChanged(object sender, EventArgs e)
        {          
            if (!rd_1.Checked)
            {
                lbl_1.Visible = false;
                return;
            }
            try
            {
                using (IlacDbContext db = new IlacDbContext())
                {
                    var result = db.Satıss
                        .GroupBy(s => new
                        {
                            s.Hasta.hasta_id,
                            s.Hasta.hasta_AdıSoyadı
                        })
                        .Select(g => new
                        {
                            FullName = g.Key.hasta_AdıSoyadı,
                            TotalCount = g.Sum(s => s.adet)  
                        })
                        .OrderByDescending(x => x.TotalCount)
                        .FirstOrDefault();

                    lbl_1.Visible = true;
                    if (result != null)
                    {
                        lbl_1.Text = $"{result.FullName} {result.TotalCount} adet ilaç almış";
                    }
                    else
                    {
                        lbl_1.Text = "Kayıt bulunamadı.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void rd_2_CheckedChanged(object sender, EventArgs e)
        {          
            if (!rd_2.Checked)
            {
                lbl_2.Visible = false;
                return;
            }
            try
            {
                using (IlacDbContext db = new IlacDbContext())
                {
                    var result = db.Satıss
                        .GroupBy(s => new
                        {
                            s.Hasta.hasta_id,
                            s.Hasta.hasta_AdıSoyadı
                        })
                        .Select(g => new
                        {
                            FullName = g.Key.hasta_AdıSoyadı,
                            TotalPrice = g.Sum(s => s.toplam_tutar)  
                        })
                        .OrderByDescending(x => x.TotalPrice)
                        .FirstOrDefault();

                    lbl_2.Visible = true;
                    if (result != null)
                    {
                        lbl_2.Text = $"{result.FullName} {result.TotalPrice:N2} TL";  
                    }
                    else
                    {
                        lbl_2.Text = "Kayıt bulunamadı.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata = {ex.Message}");
            }
        }

        private void btn_form_ilac_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

        private void combo_ilaç_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combo_ilaç.SelectedIndex < 0 || combo_ilaç.SelectedValue == null)
                return;
            {
                try
                {
                    object selectedValue = combo_ilaç.SelectedValue;


                    int selectedIlacId;
                    if (selectedValue is int)
                    {
                        selectedIlacId = (int)selectedValue;
                    }
                    else
                    {

                        if (!int.TryParse(selectedValue.ToString(), out selectedIlacId))
                        {
                            return;
                        }
                    }

                    using (IlacDbContext db = new IlacDbContext())
                    {

                        var ilac = db.Ilacs.Find(selectedIlacId);

                        if (ilac != null)
                        {
                            txt_fiyat.Text = ilac.fiyat.ToString("N2") + " TL"; 
                            HesaplaToplamTutar();
                        }
                        else
                        {
                            txt_fiyat.Text = "0,00";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fiyat yüklenirken hata: " + ex.Message + "\n\n" + ex.StackTrace);
                }
            }
        }

        private void txt_adet_TextChanged(object sender, EventArgs e)
        {
            if (combo_ilaç.SelectedValue != null && int.TryParse(txt_adet.Text, out int adet))
            {
                using (IlacDbContext db = new IlacDbContext())
                {
                    int selectedIlacId = Convert.ToInt32(combo_ilaç.SelectedValue);
                    var ilac = db.Ilacs.Find(selectedIlacId);

                    if (ilac != null && ilac.fiyat > 0)
                    {
                        decimal fiyat = Convert.ToDecimal(ilac.fiyat); 
                        decimal toplam = fiyat * adet;
                        txt_toplamtutar.Text = toplam.ToString("N2");
                    }
                }
            }
            else
            {
                txt_toplamtutar.Text = "";
            }

        }

        private void HesaplaToplamTutar()
        {
            try
            {
                if (combo_ilaç.SelectedValue == null || string.IsNullOrWhiteSpace(txt_adet.Text))
                {
                    txt_toplamtutar.Clear();
                    return;
                }

                int selectedIlacId = Convert.ToInt32(combo_ilaç.SelectedValue);

                if (!int.TryParse(txt_adet.Text, out int adet))
                {
                    txt_toplamtutar.Clear();
                    return;
                }

                using (IlacDbContext db = new IlacDbContext())
                {
                    var ilac = db.Ilacs.Find(selectedIlacId);
                    if (ilac != null)
                    {
                        decimal toplam = ilac.fiyat * adet;
                        txt_toplamtutar.Text = toplam.ToString("N2");
                    }
                }
            }
            catch
            {
                txt_toplamtutar.Clear();
            }
        }

        private void btn_form_hasta_Click(object sender, EventArgs e)
        {
            Form_Hasta form3_hasta = new Form_Hasta();
            this.Hide();
            form3_hasta.ShowDialog();
            this.Close();
        }

        private void txt_fiyat_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    string hastaAdi = row.Cells["HastaAdi"].Value?.ToString();
                    string ilacAdi = row.Cells["IlacAdi"].Value?.ToString();

                    for (int i = 0; i < combo_hasta.Items.Count; i++)
                    {
                        var item = combo_hasta.Items[i];
                        var displayText = combo_hasta.GetItemText(item);
                        if (displayText == hastaAdi)
                        {
                            combo_hasta.SelectedIndex = i;
                            break;
                        }
                    }
                    for (int i = 0; i < combo_ilaç.Items.Count; i++)
                    {
                        var item = combo_ilaç.Items[i];
                        var displayText = combo_ilaç.GetItemText(item);
                        if (displayText == ilacAdi)
                        {
                            combo_ilaç.SelectedIndex = i;
                            break;
                        }
                    }
                    txt_adet.Text = row.Cells["Adet"].Value?.ToString() ?? "";

                    decimal fiyat = Convert.ToDecimal(row.Cells["Fiyat"].Value);
                    txt_fiyat.Text = fiyat.ToString("0.00");

                    decimal toplamTutar = Convert.ToDecimal(row.Cells["ToplamTutar"].Value);
                    txt_toplamtutar.Text = toplamTutar.ToString("0.00");

                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satır seçme hatası: " + ex.Message);
            }

        }
    }
}
