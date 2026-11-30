using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Colliders;
using Models.References.DamageZone;
using Models.References.Door;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;

namespace Models.ReferencesProject.Descriptions.CompoundWall
{
	public static class CompoundWallDescriptions
	{
		[CompilerGenerated]
		private static readonly CompoundWallDescription _003CCompoundWall0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CompoundWallDescription _003CCompoundWall1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CompoundWallDescription _003CCompoundWall2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly CompoundWallDescription _003CCompoundWall3_003Ek__BackingField;

		private static Enum<CompoundWallDescription> _enum;

		public static CompoundWallDescription CompoundWall0
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall0_003Ek__BackingField;
			}
		}

		public static CompoundWallDescription CompoundWall1
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall1_003Ek__BackingField;
			}
		}

		public static CompoundWallDescription CompoundWall2
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall2_003Ek__BackingField;
			}
		}

		public static CompoundWallDescription CompoundWall3
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWall3_003Ek__BackingField;
			}
		}

		public static ReadOnlyEnum<CompoundWallDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private static CompoundWallDescription New(string id, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> doors, IReadOnlyList<KinematicObjectsControllerDescription> kinematicObjectsControllers, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, IReadOnlyList<DamageZoneDescription> damageZones)
		{
			return null;
		}
	}
}
