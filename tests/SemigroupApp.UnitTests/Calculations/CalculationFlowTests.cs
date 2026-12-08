using System.Text.Json;
using SemigroupApp.Application.Calculations.Commands.CreateCalculation;
using SemigroupApp.Application.Calculations.Commands.UpdateCalculation;
using SemigroupApp.Application.Calculations.Engine;
using SemigroupApp.Application.Calculations.Queries.GetCalculationById;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;
using CalculationEntity = SemigroupApp.Domain.Models.Calculation;

namespace SemigroupApp.UnitTests.Calculations;

public sealed class CalculationFlowTests
{
    [Fact]
    public async Task Create_Update_Retrieve_AndSerialize_UseCoreValues()
    {
        var repository = new TestCalculationRepository();
        var user = new TestCurrentUserService { UserId = 12 };
        var create = new CreateCalculationCommandHandler(user, repository);

        var created = await create.Handle(new CreateCalculationCommand([3, 5]), default);
        var core = NumericalSemigroupCore.Create([3L, 5L]);

        Assert.Equal(core.FundamentalGaps.Count, created.FundamentalGapCount);
        Assert.Equal(2, created.FundamentalGapCount);
        Assert.Equal(core.Gaps.Count, created.GapCount);
        Assert.Equal(core.FrobeniusNumber, created.FrobeniusNumber);
        Assert.Equal(new[] { 3, 5 }, created.Generators);
        var serializedResult = JsonSerializer.Serialize(created);
        var deserializedResult = JsonSerializer.Deserialize<SemigroupApp.Application.DTOs.CalculationResultDto>(serializedResult);
        Assert.NotNull(deserializedResult);
        Assert.Equal(created.Generators, deserializedResult!.Generators);
        Assert.Equal(created with { Generators = [] }, deserializedResult with { Generators = [] });

        var saved = Assert.Single(repository.Items);
        saved.Id = 41;
        Assert.Equal(created.FundamentalGapCount, saved.FundamentalGapCount);
        Assert.Equal("[3,5]", saved.GeneratorsJson);

        // Emulate a historical row whose legacy summary disagrees with the core.
        saved.FundamentalGapCount = 0;
        var update = new UpdateCalculationCommandHandler(user, repository);
        var updated = await update.Handle(new UpdateCalculationCommand(41, [5, 3, 3]), default);
        Assert.NotNull(updated);
        Assert.Equal(core.FundamentalGaps.Count, updated!.FundamentalGapCount);
        Assert.Equal("[3,5]", saved.GeneratorsJson);

        saved.FundamentalGapCount = 0;
        var get = new GetCalculationByIdQueryHandler(user, repository);
        var retrieved = await get.Handle(new GetCalculationByIdQuery(41), default);
        Assert.NotNull(retrieved);
        Assert.Equal(core.FundamentalGaps.Count, retrieved!.FundamentalGapCount);
        Assert.Equal(new[] { 3, 5 }, retrieved.Generators);
        var serializedHistory = JsonSerializer.Serialize(retrieved);
        var deserializedHistory = JsonSerializer.Deserialize<SemigroupApp.Application.DTOs.CalculationHistoryDto>(serializedHistory);
        Assert.NotNull(deserializedHistory);
        Assert.Equal(retrieved.Generators, deserializedHistory!.Generators);
        Assert.Equal(retrieved with { Generators = [] }, deserializedHistory with { Generators = [] });
    }

    private sealed class TestCurrentUserService : ICurrentUserService
    {
        public int UserId { get; init; }
    }

    private sealed class TestCalculationRepository : ICalculationRepository
    {
        public List<CalculationEntity> Items { get; } = [];

        public Task AddAsync(CalculationEntity calculation, CancellationToken cancellationToken)
        {
            Items.Add(calculation);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<CalculationEntity>> GetByUserIdAsync(int userId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CalculationEntity>>(Items.Where(item => item.UserId == userId).ToList());

        public Task<CalculationEntity?> GetByIdAndUserIdAsync(int calculationId, int userId, CancellationToken cancellationToken) =>
            Task.FromResult(Items.SingleOrDefault(item => item.Id == calculationId && item.UserId == userId));

        public Task<bool> DeleteAsync(int calculationId, int userId, CancellationToken cancellationToken) => Task.FromResult(false);
        public Task<bool> UpdateAsync(CalculationEntity calculation, CancellationToken cancellationToken) => Task.FromResult(true);
        public Task<IReadOnlyList<CalculationEntity>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CalculationEntity>>(Items);
        public Task<int> GetCountAsync(CancellationToken cancellationToken = default) => Task.FromResult(Items.Count);
        public Task<int> GetCountCreatedTodayAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }
}
