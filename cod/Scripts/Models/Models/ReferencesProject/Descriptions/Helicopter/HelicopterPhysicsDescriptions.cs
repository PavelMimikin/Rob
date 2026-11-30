using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Helicopter;

namespace Models.ReferencesProject.Descriptions.Helicopter
{
	public static class HelicopterPhysicsDescriptions
	{
		private static readonly Enum<HelicopterPhysicsDescription> _enum;

		[CompilerGenerated]
		private static readonly HelicopterPhysicsDescription _003CRomanovR22_1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HelicopterPhysicsDescription _003CRomanovR8_1_003Ek__BackingField;

		public static ReadOnlyEnum<HelicopterPhysicsDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static HelicopterPhysicsDescription RomanovR22_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR22_1_003Ek__BackingField;
			}
		}

		public static HelicopterPhysicsDescription RomanovR8_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR8_1_003Ek__BackingField;
			}
		}

		private static HelicopterPhysicsDescription New(string id, float mass, Vector3 inertiaBoxShapeSize, float centerOfMassOffsetY, float gravity, float maxLinearVelocity)
		{
			return null;
		}
	}
}
