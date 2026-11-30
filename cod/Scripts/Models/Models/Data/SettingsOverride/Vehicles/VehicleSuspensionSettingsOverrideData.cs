using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.SettingsOverride.Vehicles
{
	public class VehicleSuspensionSettingsOverrideData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003COverrideEnabled_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSuspensionRestLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSuspensionUpperLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSuspensionLowerLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSuspensionSpringStiffnessPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSuspensionSpringDamperCompressionPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CSuspensionSpringDamperReboundPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CWheelRadius_003Ek__BackingField;

		public IPrimitiveData<bool> OverrideEnabled
		{
			[CompilerGenerated]
			get
			{
				return _003COverrideEnabled_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SuspensionRestLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionRestLength_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SuspensionUpperLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionUpperLimit_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SuspensionLowerLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionLowerLimit_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SuspensionSpringStiffnessPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSpringStiffnessPercent_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SuspensionSpringDamperCompressionPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSpringDamperCompressionPercent_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> SuspensionSpringDamperReboundPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSpringDamperReboundPercent_003Ek__BackingField;
			}
		}

		public IPrimitiveData<float> WheelRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelRadius_003Ek__BackingField;
			}
		}
	}
}
