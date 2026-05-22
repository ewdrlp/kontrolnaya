using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кр1._2
{
    public interface IFilter<T>
    {
        bool IsMatch(T item);
    }
}
