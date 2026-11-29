namespace DevToDev.Core.Internal.Networks;

internal sealed class RequestHeader
{
	public string Key { get; }

	public string Value { get; }

	public bool IsNeedBase64Encode { get; }

	public RequestHeader(string key, string value, bool isNeedBase64Encode)
	{
	}
}
