using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BreakableCollider
{
	[BinarySerializable]
	public class BreakableColliderDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly byte _003CSurface_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CHit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBreakableByVehicleCollision_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBreakableByShot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBreakableByMelee_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBreakableByGrenadeDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsBreakableBySimpleDotPhysicsFlyThrough_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIncreaseDetentionPointsForBreak_003Ek__BackingField;

		public byte Surface
		{
			[CompilerGenerated]
			get
			{
				return _003CSurface_003Ek__BackingField;
			}
		}

		public int Hit
		{
			[CompilerGenerated]
			get
			{
				return _003CHit_003Ek__BackingField;
			}
		}

		public bool IsBreakableByVehicleCollision
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBreakableByVehicleCollision_003Ek__BackingField;
			}
		}

		public bool IsBreakableByShot
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBreakableByShot_003Ek__BackingField;
			}
		}

		public bool IsBreakableByMelee
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBreakableByMelee_003Ek__BackingField;
			}
		}

		public bool IsBreakableByGrenadeDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBreakableByGrenadeDamage_003Ek__BackingField;
			}
		}

		public bool IsBreakableBySimpleDotPhysicsFlyThrough
		{
			[CompilerGenerated]
			get
			{
				return _003CIsBreakableBySimpleDotPhysicsFlyThrough_003Ek__BackingField;
			}
		}

		public bool IncreaseDetentionPointsForBreak
		{
			[CompilerGenerated]
			get
			{
				return _003CIncreaseDetentionPointsForBreak_003Ek__BackingField;
			}
		}

		public BreakableColliderDescription(string id, int index, byte surface, int hit, bool isBreakableByVehicleCollision, bool isBreakableByShot, bool isBreakableByMelee, bool isBreakableByGrenadeDamage, bool isBreakableBySimpleDotPhysicsFlyThrough, bool increaseDetentionPointsForBreak)
			: base(null, 0)
		{
		}
	}
}
