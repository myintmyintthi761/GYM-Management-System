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
using Prism.Services.Dialogs;


namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for Delete_Equipment.xaml
    /// </summary>
    public partial class Delete_Equipment : Window
    {

        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-37MA7K4\MSSQLSERVER01;Initial Catalog='G:\NSBM\PROJECT\GYM MANAGEMENT SYSTEM\DATABASE\GYM MANAGEMENT.MDF';Integrated Security=True;Connect Timeout=30");
        string pwd = Class1.GetRandomPassword(20);
        string idNum;
        public Delete_Equipment()
        {
            InitializeComponent();
            Loaded += Delete_Equipments_Loaded;
        }
        private void Delete_Equipments_Loaded(object sender, EventArgs e)
        {

            string pwd = Class1.GetRandomPassword(20);
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            con.Open();
            fillGrid();
        }
        public void fillGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Items.Refresh();

            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Equipment1" +
                "";
            cmd.ExecuteNonQuery();

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.ItemsSource = dt.DefaultView;
        }


        private void Delete_Member_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Items.Refresh();

                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "delete from Equipment1 where Id = " + Convert.ToInt32(idNum) + " ";
                cmd.ExecuteNonQuery();

                fillGrid();

                NewEquFNameTxt.Text = "";
                NewEquDesTxt.Text = "";
                NewEquLNameTxt.Text = "";
                NewEquDateTxt.Text = "";
                NewCost.Text = "";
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



        private void dataGridView1_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            DataGrid gd = (DataGrid)sender;
            DataRowView row_selected = gd.SelectedItem as DataRowView;
            if (row_selected != null)
            {
                NewEquFNameTxt.Text = row_selected["Equ_name"].ToString();
                NewEquDesTxt.Text = row_selected["Description"].ToString();
                NewEquLNameTxt.Text = row_selected["Muscle_used"].ToString();
                NewEquDateTxt.Text = row_selected["Cost"].ToString();
                NewCost.Text = row_selected["Date"].ToString();

            }
            idNum = row_selected["Id"].ToString();
        }

        private void MemberNameSearch_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.Items.Refresh();

                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select * from Equipment1 where Equ_name like '%" + MemberNameSearch.Text + "%' ";
                cmd.ExecuteNonQuery();

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                dataGridView1.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MsgProfile msgProfile = new MsgProfile(ex.ToString());
                msgProfile.Show();
            }
        }
   
    
}
}
