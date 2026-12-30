
using UserManagement.Application.DTOs.Common;

namespace UserManagement.Tests;

public class PagedResultDtoTests
{
    [Fact]
    public void TotalPages_ShouldReturnTwo_WhenThereAreTwentyItems()
    {
        var result = new PagedResultDto<string>
        {
            TotalCount = 20,
            Page = 1,
            PageSize = 10
        };

        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public void TotalPages_ShouldRoundUp_WhenItemsDoNotFillLastPage()
    {
        var result = new PagedResultDto<string>
        {
            TotalCount = 21,
            Page = 1,
            PageSize = 10
        };

        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public void TotalPages_ShouldReturnZero_WhenThereAreNoItems()
    {
        var result = new PagedResultDto<string>
        {
            TotalCount = 0,
            Page = 1,
            PageSize = 10
        };

        Assert.Equal(0, result.TotalPages);
    }
}
