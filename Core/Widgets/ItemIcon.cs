using Microsoft.Xna.Framework.Graphics;
using StardewUI.Graphics;
using StardewUI.Layout;
using StardewUI.ModIntegration;

namespace StardewUI.Widgets;

/// <summary>
/// A view that renders item using <see cref="Item.drawInMenu"/>.
/// <c>(unofficial-mushymato)</c>
/// </summary>
public partial class ItemIcon : View
{
    /// <summary>
    /// The item to show.
    /// </summary>
    public Item? Item
    {
        get => field;
        set
        {
            if (field != value)
            {
                field = value;
                hoveredSubject = new(HoveredItem: value);
                OnPropertyChanged(nameof(Item));
            }
        }
    }

    /// <summary>
    /// How to fit the icon in the content area.
    /// </summary>
    /// <remarks>
    /// <see cref="Fit"/> is used to derive a base scale from the content area, this is then
    /// multiplied by <see cref="Scale"/> for the combined draw scale.
    /// Change in <see cref="Fit"/> will cause a remeasure.
    /// The native scale is considered 64x64, and so each mode behaves like this
    /// <list type="bullet">
    /// <item><see cref="ImageFit.None"/>: base scale is 1</item>
    /// <item><see cref="ImageFit.Contain"/>: base scale based on the shorter side of limit</item>
    /// <item><see cref="ImageFit.Cover"/>: base scale based on the longer side of limit</item>
    /// <item><see cref="ImageFit.Stretch"/>: invalid fit for item icons</item>
    /// </list>
    /// </remarks>
    public ImageFit Fit
    {
        get => fit.Value;
        set
        {
            if (value == ImageFit.Stretch)
            {
                Logger.Log("Cannot use ImageFit.Stretch for ItemIcon, defaulting to ImageFit.None", LogLevel.Warn);
                value = ImageFit.None;
            }
            if (fit.SetIfChanged(value))
            {
                OnPropertyChanged(nameof(Fit));
            }
        }
    }

    /// <summary>
    /// Specifies where to align the icon horizontally if the image width is different from the final layout width.
    /// </summary>
    public Alignment HorizontalAlignment
    {
        get => field;
        set
        {
            if (value != field)
            {
                field = value;
                OnPropertyChanged(nameof(HorizontalAlignment));
            }
        }
    } = Alignment.Middle;

    /// <summary>
    /// Specifies where to align the image vertically if the image height is different from the final layout height.
    /// </summary>
    public Alignment VerticalAlignment
    {
        get => field;
        set
        {
            if (value != field)
            {
                field = value;
                OnPropertyChanged(nameof(VerticalAlignment));
            }
        }
    } = Alignment.Middle;

    /// <summary>
    /// Draw scale, this is 1f based instead of 4f based.
    /// </summary>
    /// <remarks>
    /// This scale does not participate in measure.
    /// </remarks>
    public float Scale
    {
        get => field;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged(nameof(Scale));
            }
        }
    } = 1f;

    /// <summary>
    /// How to render the stack number and quality.
    /// </summary>
    public StackDrawType DrawStack
    {
        get => field;
        set
        {
            if (value != field)
            {
                field = value;
                OnPropertyChanged(nameof(DrawStack));
            }
        }
    } = StackDrawType.Draw;

    /// <summary>
    /// Tint color (multiplier) to apply when drawing.
    /// </summary>
    public Color Tint
    {
        get => field;
        set
        {
            if (value != field)
            {
                field = value;
                OnPropertyChanged(nameof(Tint));
            }
        }
    } = Color.White;

    /// <summary>
    /// Whether to draw a shadow underneath the item.
    /// </summary>
    public bool DrawShadow
    {
        get => field;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropertyChanged(nameof(DrawShadow));
            }
        }
    } = false;

    /// <inheritdoc />
    public override LookupAnythingHoveredSubject? HoveredSubject
    {
        get => hoveredSubject;
        set { }
    }


    private float fitScale = 1f;
    private float drawLeft = 0f;
    private float drawTop = 0f;
    private LookupAnythingHoveredSubject? hoveredSubject = null;
    private readonly DirtyTracker<ImageFit> fit = new(ImageFit.None);

    /// <inheritdoc />
    protected override bool IsContentDirty()
    {
        return fit.IsDirty;
    }

    /// <inheritdoc />
    protected override void OnDrawContent(ISpriteBatch b)
    {
        b.DelegateDraw(DelegatedDrawInMenu);
    }

    private void DelegatedDrawInMenu(SpriteBatch batch, Vector2 vector)
    {
        Item?.drawInMenu(batch, new(vector.X + drawLeft, vector.Y + drawTop), fitScale * Scale, 1f, 1f, DrawStack, Tint, DrawShadow);
    }

    /// <inheritdoc />
    protected override void OnMeasure(Vector2 availableSize)
    {
        var limits = Layout.GetLimits(availableSize);
        var sideLen = Fit switch
        {
            ImageFit.Contain => MathF.Min(limits.X, limits.Y),
            ImageFit.Cover => MathF.Max(limits.X, limits.Y),
            _ => 64,
        };
        fitScale = sideLen / 64f;
        ContentSize = Layout.Resolve(availableSize, () => new(sideLen));
        if (Fit != ImageFit.None)
        {
            drawLeft = HorizontalAlignment.Align(sideLen, limits.X);
            drawTop = VerticalAlignment.Align(sideLen, limits.Y);
        }
    }
}
