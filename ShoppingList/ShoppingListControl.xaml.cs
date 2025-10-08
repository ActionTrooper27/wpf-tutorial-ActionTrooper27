using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ShoppingList
{
    /// <summary>
    /// Interaction logic for ShoppingListControl.xaml
    /// </summary>
    public partial class ShoppingListControl : UserControl
    {
        public ShoppingListControl()
        {
            InitializeComponent();
        }
        //With an event listener, we always have an object
        /// <summary>
        /// Handles the button click event adding a new item to our list
        /// </summary>
        /// <param name="sender">sender of this event</param>
        /// <param name="e">metadata</param>
        public void AddItemClick(object sender, RoutedEventArgs e)
        {
            var item = new LineItem()
            {
                Name = Input.Text
            };

            if (DataContext is ICollection<LineItem> list)
            {
                list.Add(item);
            }
        }
    }
}
