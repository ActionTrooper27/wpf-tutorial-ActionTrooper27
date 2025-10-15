using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace ShoppingList
{
    public class ShoppingListItems : ICollection<LineItem>, INotifyCollectionChanged, INotifyPropertyChanged
    {
        private List<LineItem> _items = new List<LineItem>();

        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        public event PropertyChangedEventHandler? PropertyChanged;

        //helper method to invoke PropertyChanged
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // We have code we want to execute whenever IsFound property changes within LineItem
        // This code will be executed when IsFound changes
        private void HandleItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "IsFound")
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FoundItemCount)));
            }
        }
        public int FoundItemCount
        {
            get
            {
                int count = 0;
                foreach (LineItem item in _items)
                {
                    if (item.IsFound) count++;


                }

                return count;
            }
        }

        public int NotFoundItemCount
        {
            get
            {
                return Count - FoundItemCount;
            }
        }

        #region collectionImplementation

        public int Count => ((ICollection<LineItem>)_items).Count;

        public bool IsReadOnly => ((ICollection<LineItem>)_items).IsReadOnly;

        public void Add(LineItem item)
        {
            ((ICollection<LineItem>)_items).Add(item);

            // attach HandleItemPropertyChanged to new item's PropertyChanged event handler
            item.PropertyChanged += HandleItemPropertyChanged;

            //At this point, Count, FoundItemCount, NotFOundItem count could change

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));

            
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
            
        }

        public void Clear()
        {
            foreach (LineItem item in _items)
            {
                item.PropertyChanged -= HandleItemPropertyChanged;
            }

            ((ICollection<LineItem>)_items).Clear();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        
        }

        public bool Contains(LineItem item)
        {
            return ((ICollection<LineItem>)_items).Contains(item);
        }

        public void CopyTo(LineItem[] array, int arrayIndex)
        {
            ((ICollection<LineItem>)_items).CopyTo(array, arrayIndex);
        }

        public IEnumerator<LineItem> GetEnumerator()
        {
            return ((IEnumerable<LineItem>)_items).GetEnumerator();
        }

        public bool Remove(LineItem item)
        {
            int index = _items.IndexOf(item);

            if (index != -1)
            {
                _items.Remove(item);
                item.PropertyChanged -= HandleItemPropertyChanged;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NotFoundItemCount)));
                CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));

                return true;
            }

            return false;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable)_items).GetEnumerator();
        }

        #endregion

        
    }
}
