using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Entities;
using TravelConnectBD.DAL.Interfaces;

namespace TravelConnectBD.BLL.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditLogService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogAsync(
        int performedByUserId,
        string action,
        int? targetUserId = null,
        string? description = null,
        CancellationToken cancellationToken = default)
    {
        var log = new AuditLog
        {
            PerformedByUserId = performedByUserId,
            Action = action,
            TargetUserId = targetUserId,
            Description = description,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.AuditLogs.AddAsync(log, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
