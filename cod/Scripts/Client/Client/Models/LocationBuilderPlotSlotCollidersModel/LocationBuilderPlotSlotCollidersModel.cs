using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Builder;
using Models.References.Plot;
using Models.Utils.Data.Colliders;

namespace Client.Models.LocationBuilderPlotSlotCollidersModel
{
	public class LocationBuilderPlotSlotCollidersModel : ILocationBuilderPlotSlotCollidersModel
	{
		private readonly Dictionary<OutbuildingSlotDescription, CollidersIdData> _outbuildingColliders;

		[CompilerGenerated]
		private readonly CollidersIdData _003CMainBuilding_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCompoundWall_003Ek__BackingField;

		public CollidersIdData MainBuilding
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuilding_003Ek__BackingField;
			}
		}

		public CollidersIdData CompoundWall
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall_003Ek__BackingField;
			}
		}

		public LocationBuilderPlotSlotCollidersModel(PlotSchemeDescription scheme)
		{
		}

		public CollidersIdData OutBuilding(OutbuildingSlotDescription slot)
		{
			return null;
		}
	}
}
