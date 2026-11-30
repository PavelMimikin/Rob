using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle
{
	[BinarySerializable]
	public class VehicleEngineDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CStartDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStopDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMinNormalizedSpeedForHandling_003Ek__BackingField;

		public long StartDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CStartDuration_003Ek__BackingField;
			}
		}

		public long StopDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CStopDuration_003Ek__BackingField;
			}
		}

		public float MinNormalizedSpeedForHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CMinNormalizedSpeedForHandling_003Ek__BackingField;
			}
		}

		public VehicleEngineDescription(string id, int index, long startDuration, long stopDuration, float minNormalizedSpeedForHandling)
			: base(null, 0)
		{
		}
	}
}
