using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Door;
using Models.References.Interact;

namespace Models.ReferencesProject.Descriptions.Door
{
	public class DoorContext
	{
		public Vector3 InteractPoint;

		public InteractDescription InteractDescription;

		public IReadOnlyList<SwingDoorPartDescription> SwingParts;

		public IReadOnlyList<SlideDoorPartDescription> SlideParts;

		public OBB LocalOBBForOpenedForwardState;

		public OBB LocalOBBForOpenedBackwardState;
	}
}
