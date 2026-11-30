using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class CargoConfig
	{
		[CompilerGenerated]
		private readonly int _003CRotationSectorCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CDropOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGravity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAirResistance_003Ek__BackingField;

		public int RotationSectorCount
		{
			[CompilerGenerated]
			get
			{
				return _003CRotationSectorCount_003Ek__BackingField;
			}
		}

		public Vector3 DropOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CDropOffset_003Ek__BackingField;
			}
		}

		public float Gravity
		{
			[CompilerGenerated]
			get
			{
				return _003CGravity_003Ek__BackingField;
			}
		}

		public float AirResistance
		{
			[CompilerGenerated]
			get
			{
				return _003CAirResistance_003Ek__BackingField;
			}
		}

		public CargoConfig(int rotationSectorCount, Vector3 dropOffset, float gravity, float airResistance)
		{
		}
	}
}
