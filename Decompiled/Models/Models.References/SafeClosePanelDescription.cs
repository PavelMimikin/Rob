using System.Numerics;
using Models.References.Interact;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class SafeClosePanelDescription
{
	public int EntityId { get; }

	public int DoorEntityId { get; }

	public Vector3 Position { get; }

	public InteractDescription InteractDescription { get; }

	public SafeClosePanelDescription(int entityId, int doorEntityId, Vector3 position, InteractDescription interactDescription)
	{
	}
}
