using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Yggdrasill
{
    public static class RegexHelper
    {
        public static bool IsUrl(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            return Regex.IsMatch( input, @"^s?https?://[-_.!~*'()a-zA-Z0-9;/?:@&=+$,%#]+$" );
        }
    }
}