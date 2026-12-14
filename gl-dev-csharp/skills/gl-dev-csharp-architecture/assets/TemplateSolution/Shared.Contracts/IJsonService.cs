using System.Text.Json;

namespace Shared.Contracts;

public interface IJsonService
{
	/// <summary>
	/// Performs the Serialize operation through the injectable JSON serialization service contract.
	/// </summary>
	public string Serialize<T>(T obj) where T : class;

	/// <summary>
	/// Serializes a value with the supplied JSON options.
	/// </summary>
	public string Serialize<T>(T obj, JsonSerializerOptions? options) where T : class;

	/// <summary>
	/// Performs the Deserialize operation through the injectable JSON serialization service contract.
	/// </summary>
	public T? Deserialize<T>(string s) where T : class;

	/// <summary>
	/// Reads a value using the supplied JSON options.
	/// </summary>
	public T? Deserialize<T>(string s, JsonSerializerOptions? options) where T : class;
}
