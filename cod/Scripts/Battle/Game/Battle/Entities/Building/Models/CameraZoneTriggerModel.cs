using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Physics.PhysicsBodies;

namespace Game.Battle.Entities.Building.Models
{
	public class CameraZoneTriggerModel
	{
		[CompilerGenerated]
		private readonly HashSet<PhysicsBodyId> _003CBodies_003Ek__BackingField;

		public HashSet<PhysicsBodyId> Bodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBodies_003Ek__BackingField;
			}
		}

		public bool IsTrigger { get; set; }

		public CameraZoneTriggerModel(HashSet<PhysicsBodyId> bodies)
		{
		}
	}
}
