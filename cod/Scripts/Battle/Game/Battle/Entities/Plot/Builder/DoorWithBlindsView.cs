using System;
using Game.Battle.Entities.WindowBlinds;
using Game.Battle.EntityModel.Door;

namespace Game.Battle.Entities.Plot.Builder
{
	[Serializable]
	public class DoorWithBlindsView
	{
		public DoorEntityView DoorView;

		public WindowBlindsView WindowBlindsView;
	}
}
