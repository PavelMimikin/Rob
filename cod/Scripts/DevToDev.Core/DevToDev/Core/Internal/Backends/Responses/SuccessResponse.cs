namespace DevToDev.Core.Internal.Backends.Responses
{
	internal class SuccessResponse<TJson> : BaseResponse
	{
		public TJson Json { get; set; }
	}
}
