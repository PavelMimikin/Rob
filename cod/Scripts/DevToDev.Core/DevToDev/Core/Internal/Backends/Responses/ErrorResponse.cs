using System;

namespace DevToDev.Core.Internal.Backends.Responses
{
	internal class ErrorResponse : BaseResponse
	{
		public ErrorJson Data { get; set; }

		public string StringContent { get; set; }

		public Exception ParsingException { get; set; }
	}
}
