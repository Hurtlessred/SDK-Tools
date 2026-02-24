using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace SDKTools
{
    public static class DisposableHelper
    {
        public static void DisposeAndNull(ref IDisposable disposable)
        {
            if (disposable != null)
            {
                disposable.Dispose();
                disposable = null;
            }
        }
    }

    public static class MathHelper
    {
        public static float Map(float x, float in_min, float in_max, float out_min, float out_max)
        {
            return (x - in_min) * (out_max - out_min) / (in_max - in_min) + out_min;
        }

        public static double Map(double x, double in_min, double in_max, double out_min, double out_max)
        {
            return (x - in_min) * (out_max - out_min) / (in_max - in_min) + out_min;
        }
    }

    public static class RegexHelper
    {
        public static bool IsUrl(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            return Regex.IsMatch(input, @"^s?https?://[-_.!~*'()a-zA-Z0-9;/?:@&=+$,%#]+$");
        }
    }

    public static class LotteryHelper
    {
        public interface ILotteryWeight
        {
            int LotteryWeight { get; }
        }

        private static System.Random s_Random = new System.Random();

        public static T Lot<T>(IEnumerable<T> list) where T : ILotteryWeight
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
