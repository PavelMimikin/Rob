using Framework.Replication.Data.Primitive;

namespace Models.Models.VehicleOwner;

public class VehicleOwnerModel
{
	private readonly IPrimitiveData<long> _ownerPublicId;

	private readonly long _emptyPublicId;

	private readonly string _emptyPrivateId;

	private string _ownerPrivateId;

	public string OwnerPrivateId => null;

	public long OwnerPublicId => 0L;

	public bool IsHaveOwner => false;

	public VehicleOwnerModel(IPrimitiveData<long> ownerPublicId, long emptyPublicId, string emptyPrivateId)
	{
	}

	public void Set(string ownerPrivateId, long ownerPublicId)
	{
	}

	public void Clear()
	{
	}
}
