using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList
{
    public class ShoppingListItems : ICollection<LineItem>, INotifyCollectionChanged
    {
        private List<LineItem> _items = new List<LineItem>();

        public event NotifyCollectionChangedEventHandler? CollectionChanged;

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
            CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
        
        }

        public void Clear()
        {
            ((ICollection<LineItem>)_items).Clear();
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
