using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Student_Management_System
{
    public partial class Application : Form
    {
        public Application()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btn_reg_Click(object sender, EventArgs e)
        {

            string id = txt_studentno.Text;
            string fn = txt_fn.Text;
            string ln = txt_ln.Text;
            string dob = date_time.Value.ToString();

            string gender;
            if (btn_male.Checked)
            {
                gender = "male";
            }
            else
            {
                gender = "female";
            }

            string address = txt_ad.Text;
            string email = txt_em.Text;
            string pno = txt_mp.Text;
            string hno = txt_hp.Text;
            string parname = txt_pn.Text;
            string nic = txt_nic.Text;
            string conno = txt_cn.Text;


            SqlConnection con = new SqlConnection("Data Source=DESKTOP-CEDTKHF\\SQLEXPRESS;Initial Catalog=studentdb;Integrated Security=True");

            SqlCommand cmd = null;

            cmd = new SqlCommand("insert into loginmp(fn, ln, dob, gender, ad, em, pn, hm, parentsname,nic,contactnumber) values('" + fn + "', '" + ln + "', '" + dob + "', '" + gender + "', '" + address + "', '" + email + "', '" + pno + "', '" + hno + "', '" + parname + "', '" + nic + "', '" + conno + "')", con);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("successfully Added");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex);
                con.Close();
            }

        }

        private void btn_up_Click(object sender, EventArgs e)
        {
            string id = txt_studentno.Text;
            string fn = txt_fn.Text;
            string ln = txt_ln.Text;
            string dob = date_time.Value.ToString();

            string gender;
            if (btn_male.Checked)
            {
                gender = "male";
            }
            else
            {
                gender = "female";
            }
            string address = txt_ad.Text;
            string email = txt_em.Text;
            string pno = txt_mp.Text;
            string hno = txt_hp.Text;
            string parname = txt_pn.Text;
            string nic = txt_nic.Text;
            string conno = txt_cn.Text;

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-CEDTKHF\\SQLEXPRESS;Initial Catalog=studentdb;Integrated Security=True");

            SqlCommand cmd = null;
            cmd = new SqlCommand("Update loginmp  SET fn ='" + fn + "',ln = '" + ln + "', dob ='" + dob + "', gender = '" + gender + "', ad ='" + address + "',em = '" + email + "',pn = '" + pno + "',hm = '" + hno + "',parentsname = '" + parname + "',nic = '" + nic + "',contactnumber = '" + conno + "' where studno ='" + id + "'",con);
            
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("successfully Updated");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex);
                con.Close();
            }
        }
        private void btn_del_Click(object sender, EventArgs e)
        {
            string id = txt_studentno.Text;
            string fn = txt_fn.Text;
            string ln = txt_ln.Text;
            string dob = date_time.Value.ToString();

            string gender;
            if (btn_male.Checked)
            {
                gender = "male";
            }
            else
            {
                gender = "female";
            }
            string address = txt_ad.Text;
            string email = txt_em.Text;
            string pno = txt_mp.Text;
            string hno = txt_hp.Text;
            string parname = txt_pn.Text;
            string nic = txt_nic.Text;
            string conno = txt_cn.Text;

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-CEDTKHF\\SQLEXPRESS;Initial Catalog=studentdb;Integrated Security=True");

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Delete from loginmp  where studno = '" + id + "'", con);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Successfully Deleted");
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
                con.Close();
            }


        }

        private void btn_cl_Click(object sender, EventArgs e)
        {
            txt_studentno.Clear();
            txt_fn.Clear();
            txt_ln.Clear();
            txt_ad.Clear();
            txt_em.Clear();
            txt_mp.Clear();
            txt_hp.Clear();
            txt_pn.Clear();
            txt_nic.Clear();
            txt_cn.Clear();
            date_time.CustomFormat = "yyyy/MM/dd";
            DateTime thisday = DateTime.Now;
            date_time.Text = thisday.ToString();

            btn_male.Checked = false;
            btn_female.Checked = false;


        }

        private void linkLabel_logout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            Login f1 = new Login();
            f1.Show();
        }

        private void btn_button_Click(object sender, EventArgs e)
        {
            string id = txt_studentno.Text;

            SqlConnection con = new SqlConnection("Data Source=DESKTOP-CEDTKHF\\SQLEXPRESS;Initial Catalog=studentdb;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("Select * from loginmp where studno  = '" + id + "'", con);

            try
            {
                con.Open();
                SqlDataReader myR = cmd.ExecuteReader();
                if (myR.HasRows)
                {

                    while (myR.Read())
                    {

                        txt_fn.Text = myR["fn"].ToString();
                        txt_ln.Text = myR["ln"].ToString();
                        date_time.Text = myR["dob"].ToString();
                        txt_ad.Text = myR["ad"].ToString();
                        txt_em.Text = myR["em"].ToString();
                        txt_mp.Text = myR["pn"].ToString();
                        txt_hp.Text = myR["hm"].ToString();
                        txt_pn.Text = myR["parentsname"].ToString();
                        txt_nic.Text = myR["nic"].ToString();
                        txt_cn.Text = myR["contactnumber"].ToString();
                      
                        
                        



                    }



                }
                else
                {

                    MessageBox.Show("Sorry, no record from this id..");
                }

                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex);
                con.Close();
            }




        }

        private void txt_pn_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void txt_nic_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_ln_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txt_mp_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }
    }
}