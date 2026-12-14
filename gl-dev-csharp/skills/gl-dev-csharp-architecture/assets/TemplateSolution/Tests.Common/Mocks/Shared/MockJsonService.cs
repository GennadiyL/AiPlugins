using System.Text.Json;
using Shared.Contracts;

namespace Tests.Common.Mocks.Shared;

public class MockJsonService : IJsonService
{
	public virtual string Serialize<T>(T obj) where T : class => Serialize(obj, null);

	public virtual string Serialize<T>(T obj, JsonSerializerOptions? options) where T : class => string.Empty;

	public virtual T? Deserialize<T>(string s) where T : class => Deserialize<T>(s, null);

	public virtual T? Deserialize<T>(string s, JsonSerializerOptions? options) where T : class => null;
}
