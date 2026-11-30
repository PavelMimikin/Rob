using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DirtyingSettings
{
	[BinarySerializable]
	public class DirtyingLevelSettings : MyEnumItem
	{
		[CompilerGenerated]
		private readonly IReadOnlyDictionary<byte, DirtySurfaceModifiers> _003CVehicleDirtyingModifiersBySurfaceType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<byte, DirtySurfaceModifiers> _003CCharacterDirtyingModifiersBySurfaceType_003Ek__BackingField;

		public IReadOnlyDictionary<byte, DirtySurfaceModifiers> VehicleDirtyingModifiersBySurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleDirtyingModifiersBySurfaceType_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<byte, DirtySurfaceModifiers> CharacterDirtyingModifiersBySurfaceType
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterDirtyingModifiersBySurfaceType_003Ek__BackingField;
			}
		}

		public DirtyingLevelSettings(string id, int index, Dictionary<byte, DirtySurfaceModifiers> vehicleDirtyingModifiersBySurfaceType, Dictionary<byte, DirtySurfaceModifiers> characterDirtyingModifiersBySurfaceType)
			: base(null, 0)
		{
		}
	}
}
