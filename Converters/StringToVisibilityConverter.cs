using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace CahierDeRecettes.Converters
{
    /// <summary>
    /// Converts a string value to Visibility
    /// Returns Visible if string is not null or empty, Collapsed otherwise
    /// C# 7.3 compatible implementation
    /// </summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Converts a string to Visibility
        /// </summary>
        /// <param name="value">The string value to convert</param>
        /// <param name="targetType">The target type (Visibility)</param>
        /// <param name="parameter">Optional parameter (not used)</param>
        /// <param name="culture">Culture info (not used)</param>
        /// <returns>Visibility.Visible if string is not empty, Visibility.Collapsed otherwise</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Check if value is a non-empty string
            if (value is string stringValue)
            {
                if (!string.IsNullOrEmpty(stringValue))
                {
                    return Visibility.Visible;
                }
            }

            // Return Collapsed for null or empty strings
            return Visibility.Collapsed;
        }

        /// <summary>
        /// Converts back from Visibility to string (not implemented)
        /// </summary>
        /// <param name="value">The Visibility value</param>
        /// <param name="targetType">The target type</param>
        /// <param name="parameter">Optional parameter</param>
        /// <param name="culture">Culture info</param>
        /// <returns>Not supported</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // ConvertBack is not needed for this converter
            throw new NotImplementedException("ConvertBack is not supported for StringToVisibilityConverter");
        }
    }
}
