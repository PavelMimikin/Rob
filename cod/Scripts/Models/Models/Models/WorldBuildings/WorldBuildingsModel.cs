using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models.BuildingModel;

namespace Models.Models.WorldBuildings
{
	public class WorldBuildingsModel
	{
		private readonly Dictionary<int, IBuildingModel> _models;

		[CompilerGenerated]
		private readonly ReadOnly.Dictionary<int, IBuildingModel> _003CBuildingDependEntities_003Ek__BackingField;

		public ReadOnly.Dictionary<int, IBuildingModel> BuildingDependEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingDependEntities_003Ek__BackingField;
			}
		}

		public void AddModel(int entityId, IBuildingModel model)
		{
		}

		public void RemoveModel(int entityId)
		{
		}
	}
}
