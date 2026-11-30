using System.Runtime.CompilerServices;
using ClientCore.Utils.CountAverageValue;
using ClientCore.Utils.SmoothValue;
using Framework.Core.Now;

namespace ClientCore.Time
{
	public class ClientServerShiftModel
	{
		[CompilerGenerated]
		private readonly ICountAverageValue _003CAverageValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISmoothValue _003CSmoothValue_003Ek__BackingField;

		public ICountAverageValue AverageValue
		{
			[CompilerGenerated]
			get
			{
				return _003CAverageValue_003Ek__BackingField;
			}
		}

		public ISmoothValue SmoothValue
		{
			[CompilerGenerated]
			get
			{
				return _003CSmoothValue_003Ek__BackingField;
			}
		}

		public ClientServerShiftModel(int averageValuesCount, INow now, float valueInTimeChangeSpeed)
		{
		}

		public static long CalculateShift(long serverTs, long clientTs, long rtt)
		{
			return 0L;
		}
	}
}
