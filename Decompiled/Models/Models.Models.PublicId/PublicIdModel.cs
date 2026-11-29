using Framework.Replication.Data.Primitive;

namespace Models.Models.PublicId;

public class PublicIdModel
{
	private readonly IPrimitiveData<bool> _isRegistering;

	private readonly IPrimitiveData<bool> _isUnbinding;

	private readonly IPrimitiveData<long> _publicId;

	private readonly IPrimitiveData<string> _name;

	public bool IsRegistering
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsUnbinding
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsInProcess => false;

	public bool HasPublicId => false;

	public long PublicId => 0L;

	public string Name => null;

	public PublicIdModel(IPrimitiveData<bool> isRegistering, IPrimitiveData<bool> isUnbinding, IPrimitiveData<long> publicId, IPrimitiveData<string> name)
	{
	}

	public void Set(long publicId, string name)
	{
	}

	public void UpdateName(string name)
	{
	}

	public void Unset()
	{
	}
}
