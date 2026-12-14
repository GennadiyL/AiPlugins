using Microsoft.EntityFrameworkCore;

namespace DataAccess.EntityFramework.MsSql;

/// <summary>
/// Defines the SQL Server migration service.
/// Applies pending Entity Framework migrations and reports pending and applied identifiers.
/// A host resolves the scoped service when database migration is part of startup or deployment.
/// It operates on AppDbContext configured by the SQL Server module.
/// It does not configure the connection or own application startup policy.
/// </summary>
internal sealed class AppDbMigrationService : IAppDbMigrationService
{
	private readonly AppDbContext _dbContext;

	public AppDbMigrationService(AppDbContext dbContext)
	{
		_dbContext = dbContext;
	}

	public async Task<DbMigrationResult> ApplyAsync(CancellationToken cancellationToken = default)
	{
		IReadOnlyList<string> pendingMigrationIds =
			[.. await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken)];

		await _dbContext.Database.MigrateAsync(cancellationToken);

		IReadOnlyList<string> appliedMigrationIds =
			[.. await _dbContext.Database.GetAppliedMigrationsAsync(cancellationToken)];

		return new DbMigrationResult(pendingMigrationIds, appliedMigrationIds);
	}
}
