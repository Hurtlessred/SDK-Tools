using System.Collections;
using System.Collections.Generic;

namespace SDKTools.Extensions
{
    public static class ManageableExtensions
    {
        public static T AddTo<T>(this T manageable, ICollection<IManageable> container) where T : IManageable
        {
            container.Add(manageable);

            return manageable;
        }
    }
}