using DevToDev.Core.Internal.Backends.Json.ABTests;

namespace DevToDev.Core.Internal.Backends.Responses.ABTests
{
	internal class ABTestsRemoteConfigResponse : BaseResponse
	{
		public RemoteConfigJson Data { get; set; }
	}
}
