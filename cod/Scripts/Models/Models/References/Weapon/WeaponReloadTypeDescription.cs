using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponReloadTypeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly bool _003CIsReloadingBySingleBullet_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CCanFinishReloadOnInterrupt_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsReloadInterruptedByShot_003Ek__BackingField;

		public bool IsReloadingBySingleBullet
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReloadingBySingleBullet_003Ek__BackingField;
			}
		}

		public bool CanFinishReloadOnInterrupt
		{
			[CompilerGenerated]
			get
			{
				return _003CCanFinishReloadOnInterrupt_003Ek__BackingField;
			}
		}

		public bool IsReloadInterruptedByShot
		{
			[CompilerGenerated]
			get
			{
				return _003CIsReloadInterruptedByShot_003Ek__BackingField;
			}
		}

		public WeaponReloadTypeDescription(string id, int index, bool isReloadingBySingleBullet, bool canFinishReloadOnInterrupt, bool isReloadInterruptedByShot)
			: base(null, 0)
		{
		}
	}
}
