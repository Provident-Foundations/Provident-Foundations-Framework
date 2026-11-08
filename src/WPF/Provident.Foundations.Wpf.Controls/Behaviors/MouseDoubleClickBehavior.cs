using System.Windows;
using System.Windows.Input;

namespace Provident.Foundations.Wpf.Controls.Behaviors
{
    /// <summary>
    /// Provides a behavior implementation for mouse double-click events.
    /// </summary>
    public static class MouseDoubleClickBehavior
    {
        /// <summary>
        /// Provides the command dependency property definition.
        /// </summary>
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(MouseDoubleClickBehavior),
                new PropertyMetadata(null, OnCommandChanged));

        /// <summary>
        /// Provides the command parameter dependency property definition.
        /// </summary>
        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.RegisterAttached("CommandParameter", typeof(object), typeof(MouseDoubleClickBehavior),
                new PropertyMetadata(null));

        /// <summary>
        /// Sets the command reference.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="value"></param>
        public static void SetCommand(DependencyObject target, ICommand value) =>
            target.SetValue(CommandProperty, value);

        /// <summary>
        /// Gets the command reference.
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public static ICommand GetCommand(DependencyObject target) =>
            (ICommand)target.GetValue(CommandProperty);
        public static void SetCommandParameter(DependencyObject target, object value) =>
            target.SetValue(CommandParameterProperty, value);
        public static object GetCommandParameter(DependencyObject target) =>
            target.GetValue(CommandParameterProperty);
        private static void OnCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                element.MouseLeftButtonDown -= OnMouseDoubleClick;
                if (e.NewValue != null)
                    element.MouseLeftButtonDown += OnMouseDoubleClick;
            }
        }
        private static void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && sender is UIElement element)
            {
                var command = GetCommand(element);
                var parameter = GetCommandParameter(element);
                if (command?.CanExecute(parameter) == true)
                    command.Execute(parameter);
            }
        }
    }
}