namespace backend.Contracts;

public sealed record ApiResponse<T>(
	string Message,
	T? Data = default,
	IReadOnlyDictionary<string, string[]>? Errors = null);