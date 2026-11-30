using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Helicopter.Settings
{
	[BinarySerializable]
	public class HelicopterReplicationConfig
	{
		[CompilerGenerated]
		private readonly int _003CThrustInputMaxAbsValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CThrustInputMinValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CThrustInputMaxValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTiltInputMaxAbsValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTiltInputMinValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTiltInputMaxValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRotationInputMaxAbsValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRotationInputMinValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRotationInputMaxValue_003Ek__BackingField;

		public int ThrustInputMaxAbsValue
		{
			[CompilerGenerated]
			get
			{
				return _003CThrustInputMaxAbsValue_003Ek__BackingField;
			}
		}

		public int ThrustInputMinValue
		{
			[CompilerGenerated]
			get
			{
				return _003CThrustInputMinValue_003Ek__BackingField;
			}
		}

		public int ThrustInputMaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CThrustInputMaxValue_003Ek__BackingField;
			}
		}

		public int TiltInputMaxAbsValue
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltInputMaxAbsValue_003Ek__BackingField;
			}
		}

		public int TiltInputMinValue
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltInputMinValue_003Ek__BackingField;
			}
		}

		public int TiltInputMaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CTiltInputMaxValue_003Ek__BackingField;
			}
		}

		public int RotationInputMaxAbsValue
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationInputMaxAbsValue_003Ek__BackingField;
			}
		}

		public int RotationInputMinValue
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationInputMinValue_003Ek__BackingField;
			}
		}

		public int RotationInputMaxValue
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationInputMaxValue_003Ek__BackingField;
			}
		}

		public HelicopterReplicationConfig(int thrustInputMaxAbsValue, int tiltInputMaxAbsValue, int rotationInputMaxAbsValue)
		{
		}
	}
}
