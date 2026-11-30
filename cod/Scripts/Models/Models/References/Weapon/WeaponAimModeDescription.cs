using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Weapon
{
	[BinarySerializable]
	public class WeaponAimModeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<WeaponAimCameraDescription> _003CCameraFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponShotPositionDescription _003CShotPosition_003Ek__BackingField;

		public Func<WeaponAimCameraDescription> CameraFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraFunc_003Ek__BackingField;
			}
		}

		public WeaponAimCameraDescription Camera
		{
			get
			{
				return null;
			}
		}

		public WeaponShotPositionDescription ShotPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CShotPosition_003Ek__BackingField;
			}
		}

		public WeaponAimModeDescription(string id, int index, Func<WeaponAimCameraDescription> cameraFunc, WeaponShotPositionDescription shotPosition)
			: base(null, 0)
		{
		}
	}
}
