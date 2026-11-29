using System;
using System.Net.Http;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Framework.Http.HttpTransport;

public interface IHttpTransport
{
	IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri);

	IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string Key, string Value)[] headers);

	IAwaiter<IEither<string, HttpResponse>> Send(HttpMethod method, Uri uri, (string Key, string Value)[] headers, byte[] content);
}
