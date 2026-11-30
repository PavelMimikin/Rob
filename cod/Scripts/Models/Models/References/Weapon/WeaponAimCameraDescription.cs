using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponAimCameraDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly TripodDescription _003CStand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TripodDescription _003CCrouch_003Ek__BackingField;

		public TripodDescription Stand
		{
			[CompilerGenerated]
			get
			{
				return _003CStand_003Ek__BackingField;
			}
		}

		public TripodDescription Crouch
		{
			[CompilerGenerated]
			get
			{
				return _003CCrouch_003Ek__BackingField;
			}
		}

		public WeaponAimCameraDescription(string id, int index, TripodDescription stand, TripodDescription crouch)
			: base(null, 0)
		{
		}
	}
}
