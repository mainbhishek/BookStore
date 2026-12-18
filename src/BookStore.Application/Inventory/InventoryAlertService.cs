using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;

namespace BookStore.Application.Inventory;

public sealed class InventoryAlertDto
{
    public required Guid Id { get; init; }
    public required Guid BookId { get; init; }
    public required string BookTitle { get; init; }
    public required int Stock { get; init; }
    public required int Threshold { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public DateTime? AcknowledgedAtUtc { get; init; }
}

public interface IInventoryAlertService
{
    Task EnsureLowStockAlertAsync(Book book, CancellationToken ct = default);
    Task<IReadOnlyList<InventoryAlertDto>> GetOpenAsync(CancellationToken ct = default);
    Task AcknowledgeAsync(Guid alertId, CancellationToken ct = default);
}

public sealed class InventoryAlertService : IInventoryAlertService
{
    private readonly IInventoryAlertRepository _alerts;

    public InventoryAlertService(IInventoryAlertRepository alerts) => _alerts = alerts;

    public async Task EnsureLowStockAlertAsync(Book book, CancellationToken ct = default)
    {
        var threshold = InventoryAlertDefaults.LowStockThreshold;
        if (book.Stock > threshold)
            return;

        var existing = await _alerts.GetOpenByBookAsync(book.Id, ct);
        if (existing is not null)
        {
            existing.Stock = book.Stock;
            existing.BookTitle = book.Title;
            return;
        }

        await _alerts.AddAsync(new InventoryAlert
        {
            Id = Guid.NewGuid(),
            BookId = book.Id,
            BookTitle = book.Title,
            Stock = book.Stock,
            Threshold = threshold,
            CreatedAtUtc = DateTime.UtcNow
        }, ct);
    }

    public async Task<IReadOnlyList<InventoryAlertDto>> GetOpenAsync(CancellationToken ct = default)
        => (await _alerts.GetOpenAsync(ct)).Select(Map).ToList();

    public async Task AcknowledgeAsync(Guid alertId, CancellationToken ct = default)
    {
        var alert = await _alerts.GetByIdAsync(alertId, ct) ?? throw new NotFoundException("Alert was not found.");
        if (alert.AcknowledgedAtUtc is not null) return;
        alert.AcknowledgedAtUtc = DateTime.UtcNow;
        await _alerts.SaveChangesAsync(ct);
    }

    private static InventoryAlertDto Map(InventoryAlert a) => new()
    {
        Id = a.Id,
        BookId = a.BookId,
        BookTitle = a.BookTitle,
        Stock = a.Stock,
        Threshold = a.Threshold,
        CreatedAtUtc = a.CreatedAtUtc,
        AcknowledgedAtUtc = a.AcknowledgedAtUtc
    };
}
