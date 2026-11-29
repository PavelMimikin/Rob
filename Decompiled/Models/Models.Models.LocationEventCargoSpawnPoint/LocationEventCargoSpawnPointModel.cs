using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Cargo;

namespace Models.Models.LocationEventCargoSpawnPoint;

public class LocationEventCargoSpawnPointModel
{
	private readonly IPrimitiveData<bool> _isActive;

	private readonly IPrimitiveData<bool> _isOpened;

	public LocationEventCargoSpawnPointDescription Description { get; }

	public bool IsOpened => false;

	public bool IsActive => false;

	public LocationEventCargoSpawnPointModel(LocationEventCargoData data)
	{
	}

	public void SetActive()
	{
	}

	public void Take()
	{
	}

	public void Reset()
	{
	}
}
