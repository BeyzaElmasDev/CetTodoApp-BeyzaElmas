using System.Globalization;
using Microsoft.Maui.Controls;

namespace CetTodoApp.Converters
{
   
    public class OverdueConverter : IValueConverter
    {
      
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dueDate)
            {
                
                var today = DateTime.Now.Date;
                var due = dueDate.Date;

                
                return due < today;
            }
           
            return false;
        }

        
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}