using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct ThermalMetrics
	{
		public WarningLevel WarningLevel
		{
			[IsReadOnly]
			get;
			set; }

		public float TemperatureLevel
		{
			[IsReadOnly]
			get;
			set; }

		public float TemperatureTrend
		{
			[IsReadOnly]
			get;
			set; }
	}
}
