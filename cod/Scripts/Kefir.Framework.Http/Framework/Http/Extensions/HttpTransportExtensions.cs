using System;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization.Metadata;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;

namespace Framework.Http.Extensions
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class HttpTransportExtensions
	{
		[TupleElementNames(new string[] { "Key", "Value" })]
		[System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })]
		private static readonly ValueTuple<string, string>[] _jsonHeaders;

		public static IAwaiter<IEither<string, HttpResponse>> Send(this IHttpTransport transport, HttpMethod method, string url, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] query)
		{
			return null;
		}

		public static IAwaiter<IEither<string, HttpResponse>> Send(this IHttpTransport transport, HttpMethod method, string url, string path, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] query)
		{
			return null;
		}

		public static IAwaiter<IEither<string, HttpResponse>> Send<TBody>(this IHttpTransport transport, HttpMethod method, string url, string path, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] query, TBody body, JsonTypeInfo<TBody> bodyTypeInfo)
		{
			return null;
		}

		private static Uri CreateUri(string url, string path, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] query)
		{
			return null;
		}

		private static Uri CreateUri(string url, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] query)
		{
			return null;
		}

		private static Uri AppendQuery(UriBuilder builder, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] query)
		{
			return null;
		}
	}
}
