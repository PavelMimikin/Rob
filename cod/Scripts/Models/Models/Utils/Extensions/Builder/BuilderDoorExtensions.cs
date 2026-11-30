using System.Numerics;
using Models.Data.Settlement.Doors;
using Models.Models.BuilderDoor;
using Models.Models.Door;
using Models.Models.EntityIdGenerator;
using Models.Models.LocationDoor;
using Models.References;
using Models.References.Door;
using Models.References.Interact;
using Models.References.Location;
using Models.References.Plot;

namespace Models.Utils.Extensions.Builder
{
	public static class BuilderDoorExtensions
	{
		public static int BuildEntityId(IEntityIdGenerator entityIdGenerator)
		{
			return 0;
		}

		public static void SetLocationStartValues(LocationDoorModel locationDoorModel, BattleModeDescription battleModeDescription)
		{
		}

		public static void SetDefaultState(DoorModel doorModel)
		{
		}

		public static void SetDefaultState(DatabaseDoorData doorData)
		{
		}

		public static void ClearPlotStateValue(BuilderDoorModel builderDoorModel)
		{
		}

		public static LocationBuilderDoorDescription BuildLocationBuilderDescription(int builderDoorEntityId, InteractDescription interactDescription, OrientedPoint point, Vector3 interactPoint, PlotDoorDescription plotDoorDescription)
		{
			return null;
		}
	}
}
