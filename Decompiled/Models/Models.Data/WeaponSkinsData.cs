using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.References.Weapon;

namespace Models.Data;

public class WeaponSkinsData : CompositeData
{
	public ReferenceMapData<WeaponBaseDescription, IPrimitiveData<WeaponSkinDescription>> SelectedSkins { get; }

	public SetData<WeaponSkinDescription> OwnedSkins { get; }
}
