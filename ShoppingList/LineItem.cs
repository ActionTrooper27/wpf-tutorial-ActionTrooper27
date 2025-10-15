using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList
{
    /// <summary>
    /// A class representing an item on a shopping list, 
    /// with a quantity and a flag to indicate if it has
    /// been found yet while shopping at the store.
    /// </summary>
    public class LineItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// The name of the item needed
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The quantity of the item needed
        /// </summary>
        public uint Quantity { get; set; }

        private bool _isFound = false;

        /// <summary>
        /// If the item has been found
        /// </summary>
        public bool IsFound { 
            get => _isFound; 
            set
            {
                _isFound = value;

                //IsFound just changed. Must invoke event handler

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFound)));
            }
        }

        /// <summary>
        /// Overriding ToString
        /// </summary>
        /// <returns>The item's name</returns>
        public override string ToString()
        {
            // Base means "I want to invoke a method on the base class"
            // "Pass-through"
            //return base.ToString();

            return Name;
        }
    }
}
