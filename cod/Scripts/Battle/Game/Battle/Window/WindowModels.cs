using System.Collections.Generic;
using Models.References.BreakableCollider;

namespace Game.Battle.Window
{
	public class WindowModels
	{
		private readonly List<WindowModel> _models;

		public WindowModel this[int index]
		{
			get
			{
				return null;
			}
		}

		public WindowModels(int count)
		{
		}

		public void SetBrokenCollider(LocationBreakableColliderDescription colliderDescription)
		{
		}

		public void SetUnbrokenCollider(LocationBreakableColliderDescription colliderDescription)
		{
		}
	}
}
