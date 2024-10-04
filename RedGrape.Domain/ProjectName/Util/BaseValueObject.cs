using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedGrape.Domain.ProjectName.Util
{
    public abstract class BaseValueObject<TValueObject> : IEquatable<TValueObject>
        where TValueObject : BaseValueObject<TValueObject>
    {

        public abstract IEnumerable<object> GetEqualityComonents();

        public bool Equals(TValueObject? other)
        {
            return this == other;
        }

        public override bool Equals(object? obj)
        {
            return (obj is TValueObject otherObject 
                && GetEqualityComonents().SequenceEqual(otherObject.GetEqualityComonents()));
        }

        public override int GetHashCode()
        {
            return GetEqualityComonents().Select(c => c != null ? c.GetHashCode() : 0).Aggregate((x, y) => x ^ y);
        }

        public static bool operator == (BaseValueObject<TValueObject> left, BaseValueObject<TValueObject> right)
        {
            if (left is null && right is null)
                return true;

            if (left is null || right is null)  
                return false;


            return left.Equals(right);

        }

        public static bool operator != (BaseValueObject<TValueObject> left, BaseValueObject<TValueObject> right)
        {
            return !(left == right);
        }
    }
}
