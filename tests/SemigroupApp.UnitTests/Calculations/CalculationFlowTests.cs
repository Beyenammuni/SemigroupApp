using System.Text.Json;
using SemigroupApp.Application.Admin.Calculations.Queries.GetAllCalculations;
using SemigroupApp.Application.Calculations.Commands.CreateCalculation;
using SemigroupApp.Application.Calculations.Commands.UpdateCalculation;
using SemigroupApp.Application.Calculations.Engine;
using SemigroupApp.Application.Calculations.Queries.GetCalculationById;
using SemigroupApp.Application.Calculations.Queries.GetMyHistory;
using SemigroupApp.Application.Common.Interfaces;
using SemigroupApp.Domain.Models;
using CalculationEntity = SemigroupApp.Domain.Models.Calculation;

namespace SemigroupApp.UnitTests.Calculations;

public sealed class CalculationFlowTests
{
    [Theory]
    [InlineData(new[] { 1 }, 0)]
    [InlineData(new[] { 2, 3 }, 1)]
    [InlineData(new[] { 3, 4, 5 }, 1)]
    [InlineData(new[] { 3, 5, 7 }, 1)]
    [InlineData(new[] { 3, 5 }, 2)]
    [InlineData(new[] { 5, 7, 9 }, 4)]
    public async Task Create_UsesNumericalSgpsFundamentalGapDefinition(int[] generators, int expectedCount)
    {
        var handler = new CreateCalculationCommandHandler(
            new TestCurrentUserService { UserId = 12 },
            new TestCalculationRepository());

        var result = await handler.Handle(new CreateCalculationCommand(generators), default);

        Assert.Equal(expectedCount, result.FundamentalGapCount);
    }

    [Fact]
    public void Core_ThreeFiveSevenMatchesNumericalSgpsDefinitions()
    {
        var core = NumericalSemigroupCore.Create([3, 5, 7]);

        Assert.Equal(new long[] { 1, 2, 4 }, core.Gaps);
        Assert.Equal(new long[] { 4 }, core.FundamentalGaps);
        Assert.Equal(4, core.FrobeniusNumber);
        Assert.Equal(3, core.Genus);
        Assert.Equal(2, core.ElementCount);
        Assert.Equal(3, core.SmallElementCount);
        Assert.False(core.Classifications.Symmetric.IsMember);
        Assert.True(core.Classifications.PseudoSymmetric.IsMember);
        Assert.True(core.Classifications.Arf.IsMember);
        Assert.True(core.Classifications.Med.IsMember);
        Assert.True(core.Classifications.Saturated.IsMember);
        Assert.False(core.Classifications.Perfect.IsMember);
        Assert.False(core.Classifications.Telescopic.IsMember);
    }

    [Fact]
    public async Task Create_ReturnsAllSevenResearchClassifications()
    {
        var handler = new CreateCalculationCommandHandler(
            new TestCurrentUserService { UserId = 12 },
            new TestCalculationRepository());

        var result = await handler.Handle(new CreateCalculationCommand([3, 5, 7]), default);

        Assert.False(result.IsSymmetric);
        Assert.True(result.IsPseudoSymmetric);
        Assert.True(result.IsArf);
        Assert.True(result.IsSaturated);
        Assert.True(result.IsMed);
        Assert.False(result.IsPerfect);
        Assert.False(result.IsTelescopic);

        using var json = JsonDocument.Parse(JsonSerializer.Serialize(result, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        var root = json.RootElement;
        Assert.True(root.GetProperty("isArf").GetBoolean());
        Assert.True(root.GetProperty("isSaturated").GetBoolean());
        Assert.True(root.GetProperty("isMed").GetBoolean());
        Assert.False(root.GetProperty("isPerfect").GetBoolean());
        Assert.False(root.GetProperty("isTelescopic").GetBoolean());
        Assert.False(root.GetProperty("isSymmetric").GetBoolean());
        Assert.True(root.GetProperty("isPseudoSymmetric").GetBoolean());
    }

    [Fact]
    public void Core_UnitSemigroupUsesEmptyFrobeniusIntervalAndIncludesItsConductor()
    {
        var core = NumericalSemigroupCore.Create([1]);

        Assert.Equal(-1, core.FrobeniusNumber);
        Assert.Equal(0, core.ElementCount);
        Assert.Equal(1, core.SmallElementCount);
        Assert.Empty(core.FundamentalGaps);
    }

    [Fact]
    public async Task Create_Update_Retrieve_AndSerialize_UseCoreValues()
    {
        var repository = new TestCalculationRepository();
        var user = new TestCurrentUserService { UserId = 12 };
        var create = new CreateCalculationCommandHandler(user, repository);

        var created = await create.Handle(new CreateCalculationCommand([3, 5]), default);
        var core = NumericalSemigroupCore.Create([3L, 5L]);

        AssertMatchesCore(created, core);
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
        AssertMatchesCore(updated!, core);
        Assert.Equal(core.FundamentalGaps.Count, updated!.FundamentalGapCount);
        Assert.Equal("[3,5]", saved.GeneratorsJson);

        saved.FundamentalGapCount = 0;
        var get = new GetCalculationByIdQueryHandler(user, repository);
        var retrieved = await get.Handle(new GetCalculationByIdQuery(41), default);
        Assert.NotNull(retrieved);
        AssertMatchesCore(retrieved!, core);
        Assert.Equal(core.FundamentalGaps.Count, retrieved!.FundamentalGapCount);
        Assert.Equal(new[] { 3, 5 }, retrieved.Generators);
        var serializedHistory = JsonSerializer.Serialize(retrieved);
        var deserializedHistory = JsonSerializer.Deserialize<SemigroupApp.Application.DTOs.CalculationHistoryDto>(serializedHistory);
        Assert.NotNull(deserializedHistory);
        Assert.Equal(retrieved.Generators, deserializedHistory!.Generators);
        Assert.Equal(retrieved with { Generators = [] }, deserializedHistory with { Generators = [] });
    }

    [Fact]
    public async Task History_AndAdmin_RecalculateEveryFieldForLegacyRows()
    {
        var repository = new TestCalculationRepository();
        var userEntity = new User
        {
            Id = 12,
            FullName = "Test User",
            Username = "test-user",
            Email = "test@example.invalid",
            PasswordHash = "unused"
        };
        var legacyRow = new CalculationEntity
        {
            Id = 73,
            UserId = userEntity.Id,
            User = userEntity,
            GeneratorsJson = "[3,5,7]",
            FrobeniusNumber = 0,
            ElementCount = 0,
            GapCount = 0,
            FundamentalGapCount = 0,
            SmallElementCount = 0,
            IsSymmetric = true,
            IsPseudoSymmetric = false,
            IsArf = true,
            CreatedAt = DateTime.UtcNow
        };
        repository.Items.Add(legacyRow);

        var getByIdHandler = new GetCalculationByIdQueryHandler(
            new TestCurrentUserService { UserId = userEntity.Id }, repository);
        var byId = await getByIdHandler.Handle(new GetCalculationByIdQuery(legacyRow.Id), default);
        Assert.NotNull(byId);
        AssertMatchesCore(byId!, NumericalSemigroupCore.Create([3, 5, 7]));

        var historyHandler = new GetMyHistoryQueryHandler(
            new TestCurrentUserService { UserId = userEntity.Id }, repository);
        var history = Assert.Single(await historyHandler.Handle(new GetMyHistoryQuery(), default));
        AssertCalculationFields(history.FrobeniusNumber, history.ElementCount, history.GapCount,
            history.FundamentalGapCount, history.SmallElementCount, history.IsSymmetric,
            history.IsPseudoSymmetric, history.IsArf, history.IsSaturated,
            history.IsMed, history.IsPerfect, history.IsTelescopic);

        var adminHandler = new GetAllCalculationsQueryHandler(repository);
        var admin = Assert.Single(await adminHandler.Handle(new GetAllCalculationsQuery(), default));
        AssertCalculationFields(admin.FrobeniusNumber, admin.ElementCount, admin.GapCount,
            admin.FundamentalGapCount, admin.SmallElementCount, admin.IsSymmetric,
            admin.IsPseudoSymmetric, admin.IsArf, admin.IsSaturated,
            admin.IsMed, admin.IsPerfect, admin.IsTelescopic);

        var serializedAdmin = JsonSerializer.Serialize(admin);
        var deserializedAdmin = JsonSerializer.Deserialize<SemigroupApp.Application.Admin.Calculations.DTOs.AdminCalculationDto>(serializedAdmin);
        Assert.NotNull(deserializedAdmin);
        Assert.Equal(admin with { Generators = [] }, deserializedAdmin! with { Generators = [] });
    }

    private static void AssertCalculationFields(
        int frobeniusNumber,
        int elementCount,
        int gapCount,
        int fundamentalGapCount,
        int smallElementCount,
        bool isSymmetric,
        bool isPseudoSymmetric,
        bool isArf,
        bool isSaturated,
        bool isMed,
        bool isPerfect,
        bool isTelescopic)
    {
        Assert.Equal(4, frobeniusNumber);
        Assert.Equal(2, elementCount);
        Assert.Equal(3, gapCount);
        Assert.Equal(1, fundamentalGapCount);
        Assert.Equal(3, smallElementCount);
        Assert.False(isSymmetric);
        Assert.True(isPseudoSymmetric);
        Assert.True(isArf);
        Assert.True(isSaturated);
        Assert.True(isMed);
        Assert.False(isPerfect);
        Assert.False(isTelescopic);
    }

    private static void AssertMatchesCore(
        SemigroupApp.Application.DTOs.CalculationResultDto result,
        NumericalSemigroupCore core)
    {
        Assert.Equal(core.FrobeniusNumber, result.FrobeniusNumber);
        Assert.Equal(core.ElementCount, result.ElementCount);
        Assert.Equal(core.Genus, result.GapCount);
        Assert.Equal(core.FundamentalGaps.Count, result.FundamentalGapCount);
        Assert.Equal(core.SmallElementCount, result.SmallElementCount);
        Assert.Equal(core.Classifications.Symmetric.IsMember, result.IsSymmetric);
        Assert.Equal(core.Classifications.PseudoSymmetric.IsMember, result.IsPseudoSymmetric);
        Assert.Equal(core.Classifications.Arf.IsMember, result.IsArf);
        Assert.Equal(core.Classifications.Saturated.IsMember, result.IsSaturated);
        Assert.Equal(core.Classifications.Med.IsMember, result.IsMed);
        Assert.Equal(core.Classifications.Perfect.IsMember, result.IsPerfect);
        Assert.Equal(core.Classifications.Telescopic.IsMember, result.IsTelescopic);
    }

    private static void AssertMatchesCore(
        SemigroupApp.Application.DTOs.CalculationHistoryDto result,
        NumericalSemigroupCore core)
    {
        Assert.Equal(core.FrobeniusNumber, result.FrobeniusNumber);
        Assert.Equal(core.ElementCount, result.ElementCount);
        Assert.Equal(core.Genus, result.GapCount);
        Assert.Equal(core.FundamentalGaps.Count, result.FundamentalGapCount);
        Assert.Equal(core.SmallElementCount, result.SmallElementCount);
        Assert.Equal(core.Classifications.Symmetric.IsMember, result.IsSymmetric);
        Assert.Equal(core.Classifications.PseudoSymmetric.IsMember, result.IsPseudoSymmetric);
        Assert.Equal(core.Classifications.Arf.IsMember, result.IsArf);
        Assert.Equal(core.Classifications.Saturated.IsMember, result.IsSaturated);
        Assert.Equal(core.Classifications.Med.IsMember, result.IsMed);
        Assert.Equal(core.Classifications.Perfect.IsMember, result.IsPerfect);
        Assert.Equal(core.Classifications.Telescopic.IsMember, result.IsTelescopic);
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
