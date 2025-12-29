using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NguyenManhDat_2022602543_call
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();
        public Form1()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("http://localhost/apisp/api/");
        }

        public async Task getAllData()
        {
            HttpResponseMessage respone = await client.GetAsync("getall");
            string js = await respone.Content.ReadAsStringAsync();
            List<SanPham> sp = JsonConvert.DeserializeObject<List<SanPham>>(js);
            dataGridView1.DataSource = sp;
            cbbTheLoai.DataSource = sp.Select(x => x.theLoai).Distinct().ToList();
            dataGridView1.ReadOnly = true;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await getAllData();
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham();
            sp.maSP = int.Parse(txtMaSP.Text);
            sp.tenSP = txtTenSP.Text;
            sp.theLoai = cbbTheLoai.Text;
            sp.donGia = float.Parse(txtDonGia.Text);
            string js = JsonConvert.SerializeObject(sp, Formatting.Indented);
            var send = new StringContent(js, UnicodeEncoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync("post", send);
            MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thông báo");
            await getAllData();

        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham();
            sp.maSP = int.Parse(txtMaSP.Text);
            sp.tenSP = txtTenSP.Text;
            sp.theLoai = cbbTheLoai.Text;
            sp.donGia = float.Parse(txtDonGia.Text);
            string js = JsonConvert.SerializeObject(sp, Formatting.Indented);
            var send = new StringContent(js, UnicodeEncoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PutAsync("put", send);
            MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thông báo");
            await getAllData();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {   
            HttpResponseMessage response = await client.DeleteAsync($"delete/{txtMaSP.Text}");
            MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thông báo");
            await getAllData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            SanPham chon = (SanPham)dataGridView1.CurrentRow.DataBoundItem;
            txtMaSP.Text = chon.maSP.ToString();
            txtTenSP.Text = chon.tenSP;
            cbbTheLoai.Text = chon.theLoai;
            txtDonGia.Text = chon.donGia.ToString();
        }
    }
}
