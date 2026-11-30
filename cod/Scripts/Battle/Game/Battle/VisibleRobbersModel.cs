using System.Runtime.CompilerServices;
using Models.Data.MapVisibleEntity;

namespace Game.Battle
{
	public class VisibleRobbersModel
	{
		[CompilerGenerated]
		private readonly MapVisibleEntitiesData _003CEntities_003Ek__BackingField;

		public MapVisibleEntitiesData Entities
		{
			[CompilerGenerated]
			get
			{
				return _003CEntities_003Ek__BackingField;
			}
		}

		public VisibleRobbersModel(MapVisibleEntitiesData entities)
		{
		}

		public bool TryGetVisibleRobber(int entityId, out MapVisibleEntityData visibleEntityData)
		{
			visibleEntityData = null;
			return false;
		}
	}
}
