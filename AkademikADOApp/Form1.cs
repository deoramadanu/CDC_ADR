using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// menambahkan using system.data.sqlclient


namespace AkademikADOApp
{
    // tambah form 1
    public partial class Form1 : Form
    {
        // Connection String
        string connString = @"Data Source=LAPTOP-CRRUM44H\ALFILLADEO;Initial Catalog=DBAkademikADO;Integrated Security=True";
        // Object SqlConnection
        SqlConnection conn;

        // public form 1 
        public Form1()
        {
            InitializeComponent();
        }

        // private void form 1
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // private void btnConnect_Click
        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                // tambah fungsi koneksi
                conn = new SqlConnection(connString);
                conn.Open();
                // Tambah label status
                lblStatus.Text = "status : Database Connected";
                // Tambah pesan koneksi berhasil
                MessageBox.Show("Koneksi ke database berhasil");
            }
            //Tambah catch error
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi Gagal: " + ex.Message);
            }
        }

        // private void btnDisconnect_Click
        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    // Tambah fungsi tutup koneksi
                    conn.Close();
                    // Perbaiki status koneksi
                    lblStatus.Text = "Status : Database Disconnected";
                    // Tambah pesan koneksi ditutup
                    MessageBox.Show("Koneksi ke database ditutup!");
                }
                else
                {
                    // Tambah pesan belum terkoneksi
                    MessageBox.Show("Database belum terkoneksi.");
                }
            }
            // tambah catch error
            catch (Exception ex)
            {
                // tambah pesan gagal menutup koneksi
                MessageBox.Show("Gagal menutup koneksi : " + ex.Message);
            }
        }
    }
}
