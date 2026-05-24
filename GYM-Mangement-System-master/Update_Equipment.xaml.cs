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
    /// Interaction logic for Update_Equipment.xaml
    /// </summary>
    public partial class Update_Equipment : Window
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-37MA7K4\MSSQLSERVER01;Initial Catalog='G:\NSBM\PROJECT\GYM MANAGEMENT SYSTEM\DATABASE\GYM MANAGEMENT.MDF';Integrated Security=True;Connect Timeout=30");
        string pwd = Class1.GetRandomPassword(20);
        string idNum;
        public Update_Equipment()
        {
            InitializeComponent();
            Loaded += Update_equipment_Loaded;
        }
        private void Update_equipment_Loaded(object sender, EventArgs e)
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
            cmd.CommandText = "select * from Equipment1";
            cmd.ExecuteNonQuery();

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.ItemsSource = dt.DefaultView;
        }

        private void Update_Members1_Click(object sender, RoutedEventArgs e)
        {

            dataGridView1.Items.Refresh();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "update  Equipment1 set Equ_name='" + NewNameTxt.Text + "',Description='" + NewDTxt.Text + "',Muscle_used='" + NewM.Text + "',Cost='" + NewCTxt.Text + "',Date='" + NewPTxt.Text +  "' where Id = " + Convert.ToInt32(idNum) + " ";
            cmd.ExecuteNonQuery();

            MsgProfile msgProfile = new MsgProfile("Record Update Successfully!!");
            msgProfile.Show();

            fillGrid();

            NewNameTxt.Text = "";
            NewDTxt.Text = "";
            NewM.Text = "";
            NewCTxt.Text = "";
            NewPTxt.Text = "";
           
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            EquipmentMenu equipmentMenu = new EquipmentMenu();
            this.Hide();
            equipmentMenu.Show();
        }

        private void selectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            DataGrid gd = (DataGrid)sender;
            DataRowView row_selected = gd.SelectedItem as DataRowView;
            if (row_selected != null)
            {
                NewNameTxt.Text = row_selected["Equ_name"].ToString();
                NewDTxt.Text = row_selected["Description"].ToString();
                NewM.Text = row_selected["Muscle_used"].ToString();
                NewCTxt.Text = row_selected["Cost"].ToString();
               NewPTxt.Text = row_selected["Date"].ToString();
              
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
