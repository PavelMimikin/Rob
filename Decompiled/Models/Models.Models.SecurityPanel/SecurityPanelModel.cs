using Framework.Replication.Data.Primitive;
using Models.References.SecurityPanel;

namespace Models.Models.SecurityPanel;

public class SecurityPanelModel
{
	private readonly IPrimitiveData<bool> _isHacked;

	public LocationPanelDescription Description { get; }

	public bool IsHacked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SecurityPanelModel(IPrimitiveData<bool> isHacked, LocationPanelDescription description)
	{
	}
}
