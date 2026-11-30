namespace DevToDev.Core.Internal.Networks
{
	internal interface IRequestBuilder
	{
		IRequestBuilder AppendPathSegment(string segment);

		IRequestBuilder SetQueryParameter(string key, object value);

		IRequestBuilder SetContent(BaseRequestContent content);

		IRequest Build();
	}
}
