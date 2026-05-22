using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр1._2
{
    public delegate void StorageEventHandler<T>(T item);
    public class Archive<T>
    {
        private List<T> _items = new List<T>();
        public event StorageEventHandler<T> ItemAdded;      
        public event StorageEventHandler<T> ItemSelected;
        public void Add(T item)
        {
            _items.Add(item);
            ItemAdded?.Invoke(item);
        }
        public IEnumerable<T> GetFilteredItems(IFilter<T> filter)
        {
            foreach (var item in _items)
            {
                if (filter.IsMatch(item))
                {
                    
                    ItemSelected?.Invoke(item);
                    yield return item;   
                }
            }
        }
    }
}
