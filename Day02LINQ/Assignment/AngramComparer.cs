using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    class AngramComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x == null && y == null) return true;
            if (x == null || y == null) return false;

            char[] xChars = x.ToCharArray();
            char[] yChars = y.ToCharArray();

            Array.Sort(xChars);
            Array.Sort(yChars);

            return new string(xChars) == new string(yChars);
        }

        public int GetHashCode([DisallowNull] string obj)
        {
            if (obj == null) return 0;

            char[] chars = obj.ToCharArray();
            Array.Sort(chars);
            return new string(chars).GetHashCode();
        }
    }
}
