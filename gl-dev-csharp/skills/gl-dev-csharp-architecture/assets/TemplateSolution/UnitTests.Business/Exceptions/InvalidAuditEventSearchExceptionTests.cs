using Business.Models.Exceptions;
using NUnit.Framework;

namespace UnitTests.Business.Exceptions;

/// <summary>
/// Checks both ways to report an invalid audit event search.
/// The caller sees the same message with or without a cause.
/// The wrapped failure must retain the original exception instance.
/// These checks need no database or application host.
/// </summary>
[TestFixture(Category = "Local")]
public sealed class InvalidAuditEventSearchExceptionTests
{
	[Test]
	public void Constructors_PreserveMessageAndOptionalCause()
	{
		const string message = "Invalid search criteria.";
		FormatException cause = new();
		InvalidAuditEventSearchException original = new(message);
		InvalidAuditEventSearchException wrapped = new(message, cause);

		Assert.That(original.Message, Is.EqualTo(message));
		Assert.That(original.InnerException, Is.Null);
		Assert.That(wrapped.Message, Is.EqualTo(original.Message));
		Assert.That(wrapped.InnerException, Is.SameAs(cause));
	}
}
