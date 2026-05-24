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

namespace Gym_Management_System
{
    /// <summary>
    /// Interaction logic for EquipmentMenu.xaml
    /// </summary>
    public partial class EquipmentMenu : Window
    {
        public EquipmentMenu()
        {
            InitializeComponent();
        }

        private void CardNumOn_Click(object sender, RoutedEventArgs e)
        {

            View_Equipment view_equipment = new View_Equipment();
            this.Hide();
            view_equipment.Show();
        }

        private void CardNumTwo_Click(object sender, RoutedEventArgs e)
        {
            Register_Equipment register = new Register_Equipment();
            this.Hide();
            register.Show();
        }

        private void Card4_Click(object sender, RoutedEventArgs e)
        {
            Delete_Equipment delete_equipment = new Delete_Equipment();
            this.Hide();
            delete_equipment.Show();
        }

        private void Card5_Click(object sender, RoutedEventArgs e)
        {
            Update_Equipment update_equipments = new Update_Equipment();
            this.Hide();
            update_equipments.Show();
        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            this.Hide();
            dashboard.Show();
        }
    }
}
