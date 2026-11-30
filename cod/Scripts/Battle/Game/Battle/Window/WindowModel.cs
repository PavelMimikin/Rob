using System.Collections.Generic;
using Models.References.BreakableCollider;

namespace Game.Battle.Window
{
	public class WindowModel
	{
		private readonly HashSet<LocationBreakableColliderDescription> _brokenColliders;

		public bool IsBroken
		{
			get
			{
				return false;
			}
		}

		public void AddBrokenCollider(LocationBreakableColliderDescription colliderDescription)
		{
		}

		public void RemoveBrokenCollider(LocationBreakableColliderDescription colliderDescription)
		{
		}
	}
}
