using Models.References.Builder;
using Models.Utils.Data.Colliders;

namespace Client.Models.LocationBuilderPlotSlotCollidersModel
{
	public interface ILocationBuilderPlotSlotCollidersModel
	{
		CollidersIdData MainBuilding { get; }

		CollidersIdData CompoundWall { get; }

		CollidersIdData OutBuilding(OutbuildingSlotDescription slot);
	}
}
