using Models.References.HideObject;

namespace Models.Models.HideObject;

public class HideObjectModel
{
	private const int _emptyEntityId = -1;

	private int _entityId;

	public LocationHideObjectDescription Description { get; }

	public bool IsEmpty => false;

	public int EntityId => 0;

	public HideObjectModel(LocationHideObjectDescription description)
	{
	}

	public void Set(int entityId)
	{
	}

	public void Unset()
	{
	}
}
