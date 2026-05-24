using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;

namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for Register_Equipment.xaml
    /// </summary>
    public partial class Register_Equipment : Window
    {
        public String gender;
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-37MA7K4\MSSQLSERVER01;Initial Catalog='G:\NSBM\PROJECT\GYM MANAGEMENT SYSTEM\DATABASE\GYM MANAGEMENT.MDF';Integrated Security=True;Connect Timeout=30");
        public Register_Equipment()
        {
            InitializeComponent();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
           
           

            try
            {
                if (regNTxt.Text == "" || regDTxt.Text == "" || regMTxt.Text == "" || regCTxt.Text == "" || regATxt.Text == "")
                {
                    MsgProfile msgBox = new MsgProfile("All Fields are required!!");
                    msgBox.Show();
                }
                else
                {
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into Equipment1(Equ_name,Description,Muscle_used,Cost,Date) values('" + regNTxt.Text + "','" + regDTxt.Text + "','" + regMTxt.Text + "','" + regCTxt.Text + "','" + regATxt.Text + "')";
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MsgProfile msgBox = new MsgProfile("Registered Succefully!! Welcome ");
                    msgBox.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            regNTxt.Clear();
            regDTxt.Clear();
            regMTxt.Clear();
            regCTxt.Clear();
            regATxt.Clear();
            
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {

            Dashboard dashboard = new Dashboard();
            this.Hide();
            dashboard.Show();
        }
    }
}
