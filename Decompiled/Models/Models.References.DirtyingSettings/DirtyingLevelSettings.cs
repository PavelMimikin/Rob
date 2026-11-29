using System.Collections.Generic;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.DirtyingSettings;

[BinarySerializable]
public class DirtyingLevelSettings : MyEnumItem
{
	public IReadOnlyDictionary<byte, DirtySurfaceModifiers> VehicleDirtyingModifiersBySurfaceType { get; }

	public IReadOnlyDictionary<byte, DirtySurfaceModifiers> CharacterDirtyingModifiersBySurfaceType { get; }

	public DirtyingLevelSettings(string id, int index, Dictionary<byte, DirtySurfaceModifiers> vehicleDirtyingModifiersBySurfaceType, Dictionary<byte, DirtySurfaceModifiers> characterDirtyingModifiersBySurfaceType)
		: base(null, 0)
	{
	}
}
