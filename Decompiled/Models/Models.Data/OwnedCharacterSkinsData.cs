using Framework.Replication.Data;
using Framework.Replication.Data.Set;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Character.Customizer;

namespace Models.Data;

public class OwnedCharacterSkinsData : CompositeData
{
	public SetData<CharacterBodyDescription> Bodies { get; }

	public SetData<CharacterFBodyDescription> FBodies { get; }

	public SetData<CharacterBagDescription> Bags { get; }

	public SetData<CharacterMaskDescription> Masks { get; }

	public SetData<CharacterKeychainDescription> Keychains { get; }

	private static SetData<T> Build<T>(int capacity, ReadOnlyEnum<T> @enum) where T : class, IEnumItem
	{
		return null;
	}
}
