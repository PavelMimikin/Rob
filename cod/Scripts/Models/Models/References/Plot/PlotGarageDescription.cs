using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Plot
{
	[BinarySerializable]
	public class PlotGarageDescription<T> where T : class, IEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CSpawnLootPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<T, PlotGarageSlotDescription>> _003CSlotsLazy_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Vector3 SpawnLootPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CSpawnLootPoint_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<T, PlotGarageSlotDescription>> SlotsLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CSlotsLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<T, PlotGarageSlotDescription> Slots
		{
			get
			{
				return null;
			}
		}

		public PlotGarageDescription(Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, Lazy<IReadOnlyDictionary<T, PlotGarageSlotDescription>> slotsLazy)
		{
		}

		public static PlotGarageDescription<T> New(Vector3 position, Vector3 spawnLootPoint, Vector3 interactPoint, InteractDescription interactDescription, IReadOnlyDictionary<T, PlotGarageSlotDescription> slots)
		{
			return null;
		}
	}
}
