using System.Runtime.CompilerServices;
using Framework.Utility.CsvWriter;

namespace Framework.Analytics.AnalyticsRequest
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	public interface IAnalyticsRequest
	{
		string Tag { get; }

		void Write(ref CsvWriter writer);
	}
}
