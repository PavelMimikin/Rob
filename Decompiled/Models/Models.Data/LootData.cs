using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Battle;
using Models.References.Character.Customizer;

namespace Models.Data;

public class LootData : CompositeData
{
	public IPrimitiveData<int> SpawnTickIndex { get; }

	public IPrimitiveData<float> X { get; }

	public IPrimitiveData<float> Y { get; }

	public IPrimitiveData<float> Z { get; }

	public IPrimitiveData<CharacterBagDescription> BagDescription { get; }

	public IPrimitiveData<PlayerRoleDescription> Role { get; }
}
