namespace CashFlow.Infrastructure.Abstractions;

/// <summary>
/// Provides pagination metadata for a paged result set, including information about the current page, page size,
/// total items, total pages, and navigation between pages.
/// </summary>
/// <remarks>This class is typically used to convey pagination details alongside a collection of data
/// items in APIs or user interfaces. It enables clients to understand the structure of the paged data and to
/// implement navigation controls such as next, previous, or direct page selection. All properties are intended to
/// be set based on the current query context and should be kept in sync with the actual data returned.</remarks>
public class PaginationMetadata
{
    /// <summary>
    /// Gets or sets the current page number in a paginated collection.
    /// </summary>
    /// <remarks> The Page property indicates the current page being viewed or requested. It is typically a positive integer starting from 1. Ensure that this value is set correctly to reflect the actual page of data being returned.</remarks>
    public long Page { get; set; }

    /// <summary>
    /// Gets or sets the size of a page, in bytes, used for data retrieval operations.
    /// </summary>
    /// <remarks>Adjusting the page size can affect performance and memory usage, particularly when
    /// working with large datasets. Choose a value that balances efficient data transfer with available system
    /// resources.</remarks>
    public long PageSize { get; set; }

    /// <summary>
    /// Gets or sets the total number of items in the collection.
    /// </summary>
    /// <remarks>This property reflects the total count of items, which may be used for pagination or
    /// display purposes. Ensure that the value is updated appropriately when items are added or removed from the
    /// collection.</remarks>
    public long TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the total number of pages available in the dataset.
    /// </summary>
    /// <remarks>This property reflects the total count of pages that can be retrieved based on the
    /// current pagination settings. It is useful for determining how many pages of data exist when implementing
    /// pagination in a user interface.</remarks>
    public long TotalPages { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether there is a previous page of data available.
    /// </summary>
    /// <remarks>This property is typically used in pagination scenarios to determine if the user can
    /// navigate back to a previous set of results.</remarks>
    public bool HasPreviousPage { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether there is a next page of results available.
    /// </summary>
    /// <remarks>This property is typically used in pagination scenarios to determine if more data can
    /// be retrieved from a data source.</remarks>
    public bool HasNextPage { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the previous page in a paginated result set.
    /// </summary>
    /// <remarks>Use this property to retrieve or assign the page number or unique identifier for the
    /// previous page when navigating through paginated data. If there is no previous page available, this property
    /// is null.</remarks>
    public long? PreviousPage { get; set; }

    /// <summary>
    /// Gets or sets the identifier for the next page of results in a paginated response.
    /// </summary>
    /// <remarks>This property is used to retrieve the next set of results when working with paginated
    /// data. If there are no more pages, this property will be null.</remarks>
    public long? NextPage { get; set; }
}
