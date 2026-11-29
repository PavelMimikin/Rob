using Framework.Replication.Data;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.Set;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Helicopter;
using Models.References.Mail;
using Models.References.Weapon;

namespace Models.Data.Mail;

public class MailData : CompositeData
{
	public IPrimitiveData<MailDescription> Description { get; }

	public IPrimitiveData<long> ReceivedTs { get; }

	public IPrimitiveData<bool> IsRead { get; }

	public IPrimitiveData<bool> IsCoinsClaimed { get; }

	public IPrimitiveData<bool> IsCryptoCoinsClaimed { get; }

	public IPrimitiveData<int> CryptoCoinsAmount { get; }

	public IPrimitiveData<int> CoinsAmount { get; }

	public IPrimitiveData<int> CashAmount { get; }

	public IPrimitiveData<int> ClaimedCashAmount { get; }

	public SetData<CharacterBodyDescription> Bodies { get; }

	public SetData<CharacterFBodyDescription> FBodies { get; }

	public SetData<CharacterBagDescription> Bags { get; }

	public SetData<CharacterMaskDescription> Masks { get; }

	public SetData<CharacterKeychainDescription> Keychains { get; }

	public SetData<CarDescription> Cars { get; }

	public SetData<HelicopterDescription> Helicopters { get; }

	public SetData<WeaponSkinDescription> WeaponSkins { get; }

	public ListData<MailAttachmentItemData> Items { get; }

	private static SetData<T> BuildSkinsSetData<T>(int capacity, ReadOnlyEnum<T> @enum) where T : class, IEnumItem
	{
		return null;
	}
}
