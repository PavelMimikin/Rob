using System;
using System.Numerics;
using Models.References.Interact;
using Models.References.KinematicObject;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class SafeDoorDescription
{
	public int EntityId { get; }

	public Vector3 Position { get; }

	public long UnlockTime { get; }

	public Func<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerFunc { get; }

	public KinematicObjectsControllerEntityDescription KinematicObjectsController => null;

	public long OpenDelayTime { get; }

	public long CloseDelayTime { get; }

	public InteractDescription InteractDescription { get; }

	public SafeDoorDescription(int entityId, Vector3 position, long unlockTime, Func<KinematicObjectsControllerEntityDescription> kinematicObjectsControllerFunc, long openDelayTime, long closeDelayTime, InteractDescription interactDescription)
	{
	}

	public static SafeDoorDescription New(int entityId, Vector3 position, long unlockTime, KinematicObjectsControllerEntityDescription kinematicObjectsController, long openDelayTime, long closeDelayTime, InteractDescription interactDescription)
	{
		return null;
	}
}
