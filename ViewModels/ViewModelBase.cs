using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CahierDeRecettes.ViewModels
{
    /// <summary>
    /// Base ViewModel class implementing INotifyPropertyChanged
    /// All ViewModels should inherit from this class to support data binding
    /// C# 7.3 compatible implementation
    /// </summary>
    public class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// Event raised when a property value changes
        /// This is required by INotifyPropertyChanged interface
        /// WPF listens to this event to update the UI automatically
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the PropertyChanged event for a specific property
        /// Call this method in property setters to notify the UI of changes
        /// </summary>
        /// <param name="propertyName">Name of the property that changed</param>
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            // C# 7.3 compatible null check and event invocation
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        /// Helper method to set a property value and raise PropertyChanged
        /// This reduces boilerplate code in property setters
        /// </summary>
        /// <typeparam name="T">Type of the property</typeparam>
        /// <param name="field">Reference to the backing field</param>
        /// <param name="value">New value to set</param>
        /// <param name="propertyName">Name of the property (auto-filled)</param>
        /// <returns>True if value changed, false if same value</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            // Check if value is actually different
            if (Equals(field, value))
            {
                return false;
            }

            // Set new value
            field = value;

            // Notify UI of change
            OnPropertyChanged(propertyName);

            return true;
        }
    }
}
