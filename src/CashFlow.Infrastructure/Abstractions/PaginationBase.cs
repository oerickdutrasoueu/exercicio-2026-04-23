namespace CashFlow.Infrastructure.Abstractions;

/// <summary>
/// Represents a pagination request using offset and limit semantics.
/// </summary>
/// <remarks>This model controls page size, page number, and derived offsets for API queries.</remarks>
public class PaginationBase
{
    /// <summary>
    /// Stores the current page number.
    /// </summary>
    /// <remarks>The default value is 1.</remarks>
    private long _page = 1;

    /// <summary>
    /// Stores the page size for results.
    /// </summary>
    /// <remarks>The default value is 20.</remarks>
    private long _pageSize = 20;

    /// <summary>
    /// Defines the maximum allowed page size.
    /// </summary>
    /// <remarks>This constant prevents overly large requests.</remarks>
    private const long MaxPageSize = 100;

    /// <summary>
    /// Gets or sets the page number to return.
    /// </summary>
    /// <remarks>Values less than 1 are normalized to 1.</remarks>
    public long Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    /// <summary>
    /// Gets or sets the page size for results.
    /// </summary>
    /// <remarks>Values are normalized to the range 1 to 100.</remarks>
    public long PageSize
    {
        get => _pageSize;
        set
        {
            if (value > MaxPageSize)
            {
                _pageSize = MaxPageSize;
            }
            else if (value < 1)
            {
                _pageSize = 1;
            }
            else
            {
                _pageSize = value;
            }
        }
    }

    /// <summary>
    /// Gets the calculated offset for pagination.
    /// </summary>
    /// <remarks>This value is computed as (Page - 1) * PageSize.</remarks>
    public long Offset => (Page - 1) * PageSize;

    /// <summary>
    /// Gets the maximum allowed page size.
    /// </summary>
    /// <remarks>This value protects the system from overly large requests.</remarks>
    public static long MaximumPageSize => MaxPageSize;
}
