using System.Runtime.CompilerServices;

namespace DevToDev.Core.Internal.Backends.Responses.Report
{
	internal class FailureReportResult : BaseReportResult
	{
		[CompilerGenerated]
		private readonly int _003CStatusCode_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CStatusCodeDescription_003Ek__BackingField;

		public int StatusCode
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCode_003Ek__BackingField;
			}
		}

		public string StatusCodeDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CStatusCodeDescription_003Ek__BackingField;
			}
		}

		public FailureReportResult(int statusCode, string statusCodeDescription)
		{
		}
	}
}
