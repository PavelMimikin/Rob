using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement;

public class SettlementCommonPartData : CompositeData
{
	public IPrimitiveData<int> SpotsPresetIndex { get; }

	public IPrimitiveData<long> OwnerPublicId { get; }

	public IPrimitiveData<string> OwnerNickname { get; }

	public IPrimitiveData<string> OwnerClanTag { get; }

	public IPrimitiveData<bool> IsSectorHasOwner { get; }

	public IPrimitiveData<bool> IsCentralSectorHasOwner { get; }

	public IPrimitiveData<bool> HasOwner { get; }
}
