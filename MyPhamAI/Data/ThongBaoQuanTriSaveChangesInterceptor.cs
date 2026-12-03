using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MyPhamAI.Hubs;
using MyPhamAI.Models;

namespace MyPhamAI.Data;

public sealed class ThongBaoQuanTriSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IHubContext<LiveChatHub> _hub;
    private bool _canPhatThongBao;

    public ThongBaoQuanTriSaveChangesInterceptor(IHubContext<LiveChatHub> hub) => _hub = hub;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        GhiNhanThayDoi(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        GhiNhanThayDoi(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        PhatThongBaoAsync().GetAwaiter().GetResult();
        return base.SavedChanges(eventData, result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        await PhatThongBaoAsync();
        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData)
    {
        _canPhatThongBao = false;
        base.SaveChangesFailed(eventData);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        _canPhatThongBao = false;
        return base.SaveChangesFailedAsync(eventData, cancellationToken);
    }

    private void GhiNhanThayDoi(DbContext? context)
    {
        if (context is null) return;
        _canPhatThongBao |= context.ChangeTracker.Entries().Any(x =>
            x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted
            && x.Entity is DonHang or ThanhToan or CuocTroChuyen or PhieuNhap or PhieuXuat or PhieuKiemKe);
    }

    private async Task PhatThongBaoAsync()
    {
        if (!_canPhatThongBao) return;
        _canPhatThongBao = false;
        await _hub.Clients.Group(LiveChatHub.NhomNhanVien).SendAsync("ThongBaoQuanTriThayDoi");
    }
}
