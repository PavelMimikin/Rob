using ClientCore.Utils.CountAverageValue;
using ClientCore.Utils.SmoothValue;
using Framework.Core.Now;

namespace ClientCore.Time;

public class ClientServerShiftModel
{
	public ICountAverageValue AverageValue { get; }

	public ISmoothValue SmoothValue { get; }

	public ClientServerShiftModel(int averageValuesCount, INow now, float valueInTimeChangeSpeed)
	{
	}

	public static long CalculateShift(long serverTs, long clientTs, long rtt)
	{
		return 0L;
	}
}
