using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Updater;
using Models.References.Location;
using Models.RegularGrid;

namespace Game.Battle.Target
{
	public class InteractAreasNearPlayerModel
	{
		[CompilerGenerated]
		private readonly Models.RegularGrid.RegularGrid _003CDynamicInteractAreaTargetEntitiesRegularGrid_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<InteractAreasTargetObject> _003CInteractAreasNearToPlayer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<int, InteractAreasTargetObject> _003CTargetByGridId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<InteractAreasTargetObject, IDisposableUpdater> _003CRegularGridUpdaters_003Ek__BackingField;

		public int GeneratorGridId;

		public Models.RegularGrid.RegularGrid DynamicInteractAreaTargetEntitiesRegularGrid
		{
			[CompilerGenerated]
			get
			{
				return _003CDynamicInteractAreaTargetEntitiesRegularGrid_003Ek__BackingField;
			}
		}

		public HashSet<InteractAreasTargetObject> InteractAreasNearToPlayer
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractAreasNearToPlayer_003Ek__BackingField;
			}
		}

		public Dictionary<int, InteractAreasTargetObject> TargetByGridId
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetByGridId_003Ek__BackingField;
			}
		}

		public Dictionary<InteractAreasTargetObject, IDisposableUpdater> RegularGridUpdaters
		{
			[CompilerGenerated]
			get
			{
				return _003CRegularGridUpdaters_003Ek__BackingField;
			}
		}

		public InteractAreasNearPlayerModel(LocationDescription locationDescription)
		{
		}
	}
}
