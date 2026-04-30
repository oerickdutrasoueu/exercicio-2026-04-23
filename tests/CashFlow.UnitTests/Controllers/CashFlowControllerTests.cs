using CashFlow.Api.Controllers;
using CashFlow.Application.CashFlow.Models.Requests;
using CashFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CashFlow.UnitTests.Controllers;

public sealed class CashFlowControllerTests
{
    private static CashFlowController CreateController(IMediator mediator)
    {
        var controller = new CashFlowController(mediator);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext(),
        };
        return controller;
    }

    private static CashFlowResponse FakeResponse(EntryType type = EntryType.Income) =>
        new(
            Guid.NewGuid(),
            100m,
            type,
            DateTime.UtcNow.AddHours(-1),
            type == EntryType.Income ? 100m : -100m,
            DateTime.UtcNow,
            null,
            null
        );

    // -----------------------------------------------------------------------
    // GetAll
    // -----------------------------------------------------------------------

    [Fact]
    public async Task GetAll_ReturnsOkWithPaginatedResult()
    {
        var mediator = new Mock<IMediator>();
        var paged = new PaginationResult<CashFlowResponse>(
            [FakeResponse()],
            PaginationResult<CashFlowResponse>.CreatePaginationMetadata(1, 20, 1)
        );
        mediator
            .Setup(m => m.Send(It.IsAny<GetCashFlowsRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(paged);

        var controller = CreateController(mediator.Object);

        var result = await controller.GetAll(null, null, null, 1, 20, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<Result<PaginationResult<CashFlowResponse>>>(ok.Value);
        Assert.True(body.Success);
        Assert.Single(body.Data!.Data);
    }

    // -----------------------------------------------------------------------
    // GetById
    // -----------------------------------------------------------------------

    [Fact]
    public async Task GetById_EntityFound_ReturnsOk()
    {
        var mediator = new Mock<IMediator>();
        var fake = FakeResponse();
        mediator
            .Setup(m => m.Send(It.IsAny<GetCashFlowByIdRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fake);

        var result = await CreateController(mediator.Object)
            .GetById(fake.Id, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<Result<CashFlowResponse>>(ok.Value);
        Assert.True(body.Success);
        Assert.Equal(fake.Id, body.Data!.Id);
    }

    [Fact]
    public async Task GetById_EntityNotFound_ReturnsNotFound()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<GetCashFlowByIdRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CashFlowResponse?)null);

        var result = await CreateController(mediator.Object)
            .GetById(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // -----------------------------------------------------------------------
    // GetSummary
    // -----------------------------------------------------------------------

    [Fact]
    public async Task GetSummary_ReturnsOkWithSummary()
    {
        var mediator = new Mock<IMediator>();
        var summary = new CashFlowSummaryResponse(
            1000m,
            300m,
            700m,
            [new DailyConsolidationResponse(DateTime.UtcNow.Date, 1000m, 300m, 700m)]
        );
        mediator
            .Setup(m =>
                m.Send(It.IsAny<GetCashFlowSummaryRequest>(), It.IsAny<CancellationToken>())
            )
            .ReturnsAsync(summary);

        var result = await CreateController(mediator.Object)
            .GetSummary(null, null, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<Result<CashFlowSummaryResponse>>(ok.Value);
        Assert.Equal(700m, body.Data!.Balance);
        Assert.Single(body.Data.DailyBalances);
    }

    // -----------------------------------------------------------------------
    // Create
    // -----------------------------------------------------------------------

    [Fact]
    public async Task Create_ReturnsOkWithCreatedEntry()
    {
        var mediator = new Mock<IMediator>();
        var fake = FakeResponse();
        mediator
            .Setup(m => m.Send(It.IsAny<CreateCashFlowRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fake);

        var request = new CreateCashFlowRequest(
            100m,
            EntryType.Income,
            DateTime.UtcNow.AddHours(-1)
        );
        var result = await CreateController(mediator.Object)
            .Create(request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<Result<CashFlowResponse>>(ok.Value);
        Assert.True(body.Success);
    }

    // -----------------------------------------------------------------------
    // Update
    // -----------------------------------------------------------------------

    [Fact]
    public async Task Update_EntityFound_ReturnsOk()
    {
        var mediator = new Mock<IMediator>();
        var fake = FakeResponse();
        mediator
            .Setup(m => m.Send(It.IsAny<UpdateCashFlowRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fake);

        var request = new UpdateCashFlowRequest(
            fake.Id,
            100m,
            EntryType.Income,
            DateTime.UtcNow.AddHours(-1)
        );
        var result = await CreateController(mediator.Object)
            .Update(fake.Id, request, CancellationToken.None);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Update_EntityNotFound_ReturnsNotFound()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<UpdateCashFlowRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CashFlowResponse?)null);

        var id = Guid.NewGuid();
        var request = new UpdateCashFlowRequest(
            id,
            100m,
            EntryType.Expense,
            DateTime.UtcNow.AddHours(-1)
        );
        var result = await CreateController(mediator.Object)
            .Update(id, request, CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    // -----------------------------------------------------------------------
    // Delete
    // -----------------------------------------------------------------------

    [Fact]
    public async Task Delete_EntityDeleted_ReturnsOk()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<DeleteCashFlowRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await CreateController(mediator.Object)
            .Delete(Guid.NewGuid(), CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<Result<bool>>(ok.Value);
        Assert.True(body.Data);
    }

    [Fact]
    public async Task Delete_EntityNotFound_ReturnsNotFound()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<DeleteCashFlowRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await CreateController(mediator.Object)
            .Delete(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
