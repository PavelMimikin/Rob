using Framework.Utility.CsvWriter;

namespace Framework.Analytics.AnalyticsRequest;

public interface IAnalyticsRequest
{
	string Tag { get; }

	void Write(ref CsvWriter writer);
}
