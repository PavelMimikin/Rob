using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.Models.EntityIdGenerator;
using Models.References.Builder;
using Models.References.BuildingLoot;
using Models.References.Location;
using Models.References.Plot;

namespace Models.Models.PlotDescriptionBuilder
{
	public static class PlotDescriptionBuilder
	{
		public static PlotDescription Build(IEntityIdGenerator entityIdGenerator, Vector3 position, Quaternion orientation, PlotGradeDescription plotGradeDescription)
		{
			return null;
		}

		private static HashSet<int> BuildMainBuildingEntities(MainBuildingEntityIds mainBuildingEntityIds)
		{
			return null;
		}

		private static IReadOnlyDictionary<int, OutbuildingSlotDescription> BuildOutbuildingEntities(Dictionary<OutbuildingSlotDescription, OutbuildingEntityIds> outbuildingsEntityIds)
		{
			return null;
		}

		private static HashSet<int> BuildCompoundWallEntities(CompoundWallEntityIds compoundWallEntityIds)
		{
			return null;
		}

		private static LocationBuildingLootDescription BuildBuildingLootDescription(IEntityIdGenerator entityIdGenerator, Vector3 plotPosition, Quaternion plotOrientation, Vector3 lootPosition)
		{
			return null;
		}

		private static LocationPlotConstructionSlotDescription BuildPlotConstructionSlot(IEntityIdGenerator entityIdGenerator, Vector3 plotPosition, Quaternion plotOrientation, PlotConstructionSlotDescription plotConstructionSlot)
		{
			return null;
		}

		private static ArchitectTableDescription BuildArchitectTableDescription(IEntityIdGenerator entityIdGenerator, Vector3 position, Quaternion orientation, PlotSchemeDescription plotSchemeDescription)
		{
			return null;
		}

		public static ValueTuple<IReadOnlyList<OBB>, AABB, IReadOnlyList<OrientedPoint>, IReadOnlyList<OrientedPoint>, IReadOnlyList<OrientedPoint>, IReadOnlyList<OrientedPoint>> GetConstructGeometry(Vector3 position, Quaternion orientation, PlotSchemeDescription plotSchemeDescription)
		{
			return default(ValueTuple<IReadOnlyList<OBB>, AABB, IReadOnlyList<OrientedPoint>, IReadOnlyList<OrientedPoint>, IReadOnlyList<OrientedPoint>, IReadOnlyList<OrientedPoint>>);
		}

		private static OrientedPoint CalculateEnter(Vector3 plotPosition, Quaternion plotOrientation, PlotSchemeDescription plotSchemeDescription)
		{
			return null;
		}

		private static OrientedPoint CalculateOrientedPoint(Vector3 plotPosition, Quaternion plotOrientation, OrientedPoint orientedPoint)
		{
			return null;
		}

		private static IReadOnlyList<OrientedPoint> CalculateOrientedPoints([In][IsReadOnly] ref Vector3 plotPosition, [In][IsReadOnly] ref Quaternion plotOrientation, IReadOnlyList<OrientedPoint> orientedPoints)
		{
			return null;
		}

		private static IReadOnlyList<OrientedPoint> CalculateTeleportOutPoints(Vector3 plotPosition, Quaternion plotOrientation, IReadOnlyList<OrientedPoint> schemeTeleportOutPoints)
		{
			return null;
		}

		private static IReadOnlyList<Vector3> CalculateLootTeleportOutPoints(Vector3 plotPosition, Quaternion plotOrientation, IReadOnlyList<Vector3> schemeLootTeleportOutPoints)
		{
			return null;
		}
	}
}
