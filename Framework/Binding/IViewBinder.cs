using StardewUI.Framework.Descriptors;
using StardewUI.Framework.Dom;
using StardewUI.Framework.Sources;

namespace StardewUI.Framework.Binding;

/// <summary>
/// Service for creating view bindings and their dependencies.
/// </summary>
public interface IViewBinder
{
    /// <summary>
    /// Creates a view binding.
    /// </summary>
    /// <param name="view">The view that will be bound.</param>
    /// <param name="element">The element data providing the literal or binding attributes.</param>
    /// <param name="args">The binding context used to find the appropriate target.</param>
    /// <returns>A view binding that can be used to propagate changes in the <seealso cref="BindingContext"/> or any dependent
    /// assets to the <paramref name="view"/>.</returns>
    IViewBinding Bind(IView view, IElement element, ResolutionContext args);

    /// <summary>
    /// Retrieves the descriptor for a view, which provides information about its properties.
    /// </summary>
    /// <remarks>
    /// Descriptors participate in view binding but may also be used for other purposes, such as updating child lists.
    /// </remarks>
    /// <param name="view">The view instance.</param>
    /// <returns>The descriptor for the <paramref name="view"/>.</returns>
    IViewDescriptor GetDescriptor(IView view);
}
