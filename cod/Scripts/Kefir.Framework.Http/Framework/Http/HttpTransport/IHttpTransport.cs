using System;
using System.Net.Http;
using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Http.HttpTransport
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IHttpTransport
	{
		IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri);

		IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers);

		IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, [TupleElementNames(new string[] { "Key", "Value" })][System.Runtime.CompilerServices.Nullable(new byte[] { 1, 0, 1, 1 })] ValueTuple<string, string>[] headers, byte[] content);
	}
}
