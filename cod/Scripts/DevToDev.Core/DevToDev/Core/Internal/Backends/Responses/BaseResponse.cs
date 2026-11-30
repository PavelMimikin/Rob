namespace DevToDev.Core.Internal.Backends.Responses
{
	internal abstract class BaseResponse
	{
		public int StatusCode { get; set; }

		public string StatusCodeDescription { get; set; }
	}
}
