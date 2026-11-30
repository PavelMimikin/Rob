using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Vehicles
{
	public class VehicleEngineSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003COverrideEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStartDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CStopDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CMinNormalizedSpeedForHandling_003Ek__BackingField;

		public IPrimitiveData<bool> OverrideEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003COverrideEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StartDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CStartDuration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> StopDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CStopDuration_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> MinNormalizedSpeedForHandling
		{
			[CompilerGenerated]
			get
			{
				return _003CMinNormalizedSpeedForHandling_003Ek__BackingField;
			}
		}
	}
}
