using System.Text.RegularExpressions;

namespace ConditionStructure.utils;

public class Validation
{
    public static String PHONE_NUMBER_PATTERN = "^(0)(3|5|7|8|9)[0-9]{8}$";
    public static String LICENSE_PLATE_PATTERN = "^(5[0-9])[A-Z][1-9][0-9]{5}$";
    
    public bool IsValid(String input, String pattern)
    {
        return Regex.IsMatch(input, pattern);
    }
}