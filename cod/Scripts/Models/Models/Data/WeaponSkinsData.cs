using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.References.Weapon;

namespace Models.Data
{
	public class WeaponSkinsData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<WeaponBaseDescription, IPrimitiveData<WeaponSkinDescription>> _003CSelectedSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<WeaponSkinDescription> _003COwnedSkins_003Ek__BackingField;

		public ReferenceMapData<WeaponBaseDescription, IPrimitiveData<WeaponSkinDescription>> SelectedSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedSkins_003Ek__BackingField;
			}
		}

		public SetData<WeaponSkinDescription> OwnedSkins
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedSkins_003Ek__BackingField;
			}
		}
	}
}
