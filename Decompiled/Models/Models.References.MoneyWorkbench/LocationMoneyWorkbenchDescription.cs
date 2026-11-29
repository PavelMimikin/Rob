using System.Numerics;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.MoneyWorkbench;

public class LocationMoneyWorkbenchDescription
{
	public MoneyWorkbenchDescription Description { get; }

	public MoneyWorkbenchEntityIds EntityIds { get; }

	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 InteractPoint { get; }

	public InteractDescription InteractDescription { get; }

	public LocationMoneyWorkbenchDescription(MoneyWorkbenchDescription description, MoneyWorkbenchEntityIds entityIds, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription)
	{
	}
}
