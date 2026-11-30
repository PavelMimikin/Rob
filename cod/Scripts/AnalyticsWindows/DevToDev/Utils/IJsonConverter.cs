using System.Collections.Generic;
using DevToDev.Analytics;

namespace DevToDev.Utils
{
	internal interface IJsonConverter
	{
		string ToJson(IReadOnlyDictionary<string, object> parameters);

		string ToJson(DTDFinishProgressionEventParameters parameters);

		string ToJson(DTDStartProgressionEventParameters parameters);

		string ToJson(DTDAnalyticsConfiguration configuration);
	}
}
