using System;
using System.Collections.Generic;
using System.Linq;

namespace Yggdrasill
{
    public interface IHasLotteryWeight
    {
        int LotteryWeight { get; }
    }

    public static class LotteryHelper
    {
        private static Random s_Random = new Random();

        public static T Lot<T>(IEnumerable<T> list) where T : IHasLotteryWeight
        {
            if (list == null)
            {
                throw new ArgumentNullException("Table is null");
            }

            var count = list.Count();

            if (count == 0)
            {
                throw new ArgumentException("Table is empty");
            }

            if (count == 1)
            {
                return list.ElementAt(0);
            }

            var totalWeight = list.Sum(x => x.LotteryWeight);
            var value = s_Random.Next(1, totalWeight + 1);

            for (var i = 0; i < count; ++i)
            {
                var target = list.ElementAt(i);

                if (target.LotteryWeight == 0)
                {
                    continue;
                }

                if (value <= target.LotteryWeight)
                {
                    return target;
                }
                else
                {
                    value -= target.LotteryWeight;
                }
            }

            throw new InvalidOperationException("Invalid Result");
        }
    }
}
