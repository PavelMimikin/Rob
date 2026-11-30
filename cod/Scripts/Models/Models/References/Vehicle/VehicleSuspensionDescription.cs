using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle
{
	[BinarySerializable]
	public class VehicleSuspensionDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CSuspensionRestLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionUpperLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionLowerLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionSpringStiffnessPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionSpringDamperCompressionPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSuspensionSpringDamperReboundPercent_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CWheelRadius_003Ek__BackingField;

		public float SuspensionRestLength
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionRestLength_003Ek__BackingField;
			}
		}

		public float SuspensionUpperLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionUpperLimit_003Ek__BackingField;
			}
		}

		public float SuspensionLowerLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionLowerLimit_003Ek__BackingField;
			}
		}

		public float SuspensionSpringStiffnessPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSpringStiffnessPercent_003Ek__BackingField;
			}
		}

		public float SuspensionSpringDamperCompressionPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSpringDamperCompressionPercent_003Ek__BackingField;
			}
		}

		public float SuspensionSpringDamperReboundPercent
		{
			[CompilerGenerated]
			get
			{
				return _003CSuspensionSpringDamperReboundPercent_003Ek__BackingField;
			}
		}

		public float WheelRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CWheelRadius_003Ek__BackingField;
			}
		}

		public VehicleSuspensionDescription(string id, int index, float suspensionRestLength, float wheelRadius, float suspensionSpringStiffnessPercent, float suspensionSpringDamperCompressionPercent, float suspensionSpringDamperReboundPercent, float suspensionUpperLimit, float suspensionLowerLimit)
			: base(null, 0)
		{
		}
	}
}
