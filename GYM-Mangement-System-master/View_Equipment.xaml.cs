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
using System.Data.SqlClient;
using System.Data;
using System.Windows.Interop;

namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for View_Equipment.xaml
    /// </summary>
    public partial class View_Equipment : Window
    {
        public View_Equipment()
        {
            InitializeComponent();
            Loaded += View_Equipment_Loaded;
        }
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-37MA7K4\MSSQLSERVER01;Initial Catalog='G:\NSBM\PROJECT\GYM MANAGEMENT SYSTEM\DATABASE\GYM MANAGEMENT.MDF';Integrated Security=True;Connect Timeout=30");

       
        private void View_Equipment_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Equipment1";
                cmd.ExecuteNonQuery();

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dataGridView1.ItemsSource = dt.DefaultView;

                con.Close();
            }
            catch (Exception ex)
            {
                MsgProfile msgProfile = new MsgProfile(ex.ToString());
                msgProfile.Show();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            EquipmentMenu equipmentMenu = new EquipmentMenu();
            this.Hide();
            equipmentMenu.Show();
        }

        private void InsNameSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            this.KeyDown += new KeyEventHandler(InsNameSearch_KeyDown);
        }

        private void Member_Search_Click(object sender, RoutedEventArgs e)
        {
            int i = 0;

            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Equipment1 where Equ_name like '%" + InsNameSearch.Text + "%' ";
                cmd.ExecuteNonQuery();
                con.Close();

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                i = Convert.ToInt32(dt.Rows.Count.ToString());
                dataGridView1.ItemsSource = dt.DefaultView;
                con.Close();
                if (i == 0)
                {
                    MsgProfile msgProfile = new MsgProfile("No Instructors Found!!!");
                    msgProfile.Show();
                }
            }

            catch (Exception ex)
            {
                MsgProfile msgProfile = new MsgProfile(ex.ToString());
                msgProfile.Show();
            }
        }

        private void InsNameSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Subtract)
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select * from Equipment1 where Equ_name like '%" + InsNameSearch.Text + "%' ";
                    cmd.ExecuteNonQuery();
                    con.Close();

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                    dataGridView1.ItemsSource = dt.DefaultView;
                    con.Close();
                }

                catch (Exception ex)
                {
                    MsgProfile msgProfile = new MsgProfile(ex.ToString());
                    msgProfile.Show();
                }
            }
        }
    }
}
