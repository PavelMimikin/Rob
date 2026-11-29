using System;
using System.Net.Http;
using System.Text.Json.Serialization.Metadata;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;

namespace Framework.Http.Extensions;

public static class HttpTransportExtensions
{
	private static readonly (string Key, string Value)[] _jsonHeaders;

	public static IAwaiter<IEither<string, HttpResponse>> Send(this IHttpTransport transport, HttpMethod method, string url, (string Key, string Value)[] query)
	{
		return null;
	}

	public static IAwaiter<IEither<string, HttpResponse>> Send(this IHttpTransport transport, HttpMethod method, string url, string path, (string Key, string Value)[] query)
	{
		return null;
	}

	public static IAwaiter<IEither<string, HttpResponse>> Send<TBody>(this IHttpTransport transport, HttpMethod method, string url, string path, (string Key, string Value)[] query, TBody body, JsonTypeInfo<TBody> bodyTypeInfo) where TBody : notnull
	{
		return null;
	}

	private static Uri CreateUri(string url, string path, (string Key, string Value)[] query)
	{
		return null;
	}

	private static Uri CreateUri(string url, (string Key, string Value)[] query)
	{
		return null;
	}

	private static Uri AppendQuery(UriBuilder builder, (string Key, string Value)[] query)
	{
		return null;
	}
}
