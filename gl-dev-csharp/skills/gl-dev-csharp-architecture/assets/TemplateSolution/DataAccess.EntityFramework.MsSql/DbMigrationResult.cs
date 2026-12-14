namespace DataAccess.EntityFramework.MsSql;

/// <summary>
/// Defines the database migration result.
/// Reports which migration identifiers were pending and which are applied after migration.
/// IAppDbMigrationService returns the immutable result to the invoking host.
/// It is specific to the SQL Server migration integration boundary.
/// It does not perform migration work or retain a database context.
/// </summary>
public sealed record DbMigrationResult
{
	public DbMigrationResult(IReadOnlyList<string> pendingMigrationIds, IReadOnlyList<string> appliedMigrationIds)
	{
		PendingMigrationIds = pendingMigrationIds;
		AppliedMigrationIds = appliedMigrationIds;
	}

	public IReadOnlyList<string> PendingMigrationIds { get; init; }

	public IReadOnlyList<string> AppliedMigrationIds { get; init; }

	public void Deconstruct(out IReadOnlyList<string> pendingMigrationIds, out IReadOnlyList<string> appliedMigrationIds)
	{
		pendingMigrationIds = PendingMigrationIds;
		appliedMigrationIds = AppliedMigrationIds;
	}
}
