namespace CashFlow.Infrastructure.Abstractions;

/// <summary>
/// Represents a paginated result containing a collection of items and pagination metadata.
/// </summary>
/// <remarks>This class is useful for returning a subset of data along with pagination information,
/// allowing clients to efficiently navigate through large datasets.</remarks>
/// <typeparam name="T">The type of the items in the paginated result.</typeparam>
public class PaginationResult<T>
{
    /// <summary>
    /// Gets or sets the collection of data items of type T.
    /// </summary>
    /// <remarks>This property represents the items contained in the paginated result. The collection
    /// can be empty if no items are available. Modifying the collection will update the data returned by this
    /// property.</remarks>
    public IEnumerable<T> Data { get; set; } = [];

    /// <summary>
    /// Gets or sets the pagination metadata for the current data set.
    /// </summary>
    /// <remarks>This property is useful for implementing pagination in data-driven applications,
    /// allowing clients to understand how to navigate through large sets of data efficiently.</remarks>
    public PaginationMetadata Pagination { get; set; } = new();

    /// <summary>
    /// Initializes a new instance of the PaginationResult class.
    /// </summary>
    /// <remarks>This constructor initializes an empty paginated result with default values.</remarks>
    public PaginationResult() { }

    /// <summary>
    /// Initializes a new instance of the PaginationResult class with the specified collection of data items and
    /// associated pagination metadata.
    /// </summary>
    /// <remarks>Use this constructor to create a paginated result that encapsulates both the data
    /// items and their pagination information, enabling clients to access both the results and relevant pagination
    /// context together.</remarks>
    /// <param name="data">The collection of data items to include in the paginated result. Cannot be null.</param>
    /// <param name="pagination">The pagination metadata that describes the current page, total item count, and other pagination details.
    /// Cannot be null.</param>
    public PaginationResult(IEnumerable<T> data, PaginationMetadata pagination)
    {
        Data = data;
        Pagination = pagination;
    }

    /// <summary>
    /// Creates a paginated result from the specified collection based on the provided pagination request.
    /// </summary>
    /// <remarks>The method calculates the total number of items and retrieves a subset corresponding
    /// to the requested page. Ensure that the pagination request parameters are valid to avoid unexpected
    /// results.</remarks>
    /// <param name="allItems">The complete collection of items to paginate. Cannot be null.</param>
    /// <param name="paginationRequest">The pagination request specifying the page number, page size, and offset. Must not be null.</param>
    /// <returns>A PaginationResult<T> containing the items for the requested page and associated pagination metadata.</returns>
    public static PaginationResult<T> Create(
        IEnumerable<T> allItems,
        PaginationBase paginationRequest
    )
    {
        var items = allItems.ToList();
        var totalItems = items.Count;
        var pagedItems = items
            .Skip((int)paginationRequest.Offset)
            .Take((int)paginationRequest.PageSize)
            .ToList();

        var pagination = CreatePaginationMetadata(
            paginationRequest.Page,
            paginationRequest.PageSize,
            totalItems
        );

        return new PaginationResult<T>(pagedItems, pagination);
    }

    /// <summary>
    /// Creates pagination metadata for the supplied values.
    /// </summary>
    /// <remarks>This method calculates page counts and navigation flags.</remarks>
    /// <param name="pageNumber">The current page number.</param>
    /// <param name="pageSize">The page size.</param>
    /// <param name="totalItems">The total item count.</param>
    /// <returns>The pagination metadata.</returns>
    public static PaginationMetadata CreatePaginationMetadata(
        long pageNumber,
        long pageSize,
        long totalItems
    )
    {
        // Se não houver itens, retornar página 0
        var page = totalItems == 0 ? 0 : pageNumber;
        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        var hasPreviousPage = page > 1;
        var hasNextPage = page < totalPages;

        return new PaginationMetadata
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            HasPreviousPage = hasPreviousPage,
            HasNextPage = hasNextPage,
            PreviousPage = hasPreviousPage ? page - 1 : null,
            NextPage = hasNextPage ? page + 1 : null,
        };
    }

    /// <summary>
    /// Creates an empty pagination result.
    /// </summary>
    /// <remarks>This method returns an empty data set with metadata.</remarks>
    /// <param name="pageNumber">The current page number.</param>
    /// <param name="pageSize">The page size.</param>
    /// <returns>The empty pagination result.</returns>
    public static PaginationResult<T> CreateEmptyResult(long pageNumber, long pageSize)
    {
        return new PaginationResult<T>
        {
            Data = [],
            Pagination = CreatePaginationMetadata(pageNumber, pageSize, 0),
        };
    }
}
