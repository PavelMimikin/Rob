using System;
using System.Collections.Generic;
using Models.References;
using Models.References.BuilderLoot;
using Models.References.Car;
using Models.References.Cargo;
using Models.References.DefenseBlock;
using Models.References.Grenade;
using Models.References.Helicopter;
using Models.References.PlotContainers;
using Models.References.Storage;
using Models.References.Vehicle.Trunk;

namespace Models.Replication.EntitiesParams
{
	public class EntitiesParamsModel
	{
		private readonly Dictionary<int, ValueTuple<PlotSlotDescription, int>> _plotKinematicObjectsControllers;

		private readonly Dictionary<int, CarDescription> _cars;

		private readonly Dictionary<int, HelicopterDescription> _helicopters;

		private readonly Dictionary<int, CarTrunkDescription> _carTrunks;

		private readonly Dictionary<int, HelicopterTrunkDescription> _helicopterTrunks;

		private readonly Dictionary<int, CargoDescription> _cargos;

		private readonly Dictionary<int, PlotSlotDescription> _plots;

		private readonly Dictionary<int, GrenadeDescription> _grenades;

		private readonly Dictionary<int, StorageDescription> _storageInventories;

		private readonly Dictionary<int, PlotContainerDescription> _plotContainerInventories;

		private readonly Dictionary<int, DefenseBlockDescription> _plotBuildingDefenseBlocks;

		private readonly Dictionary<int, BuilderLootDescription> _builderLootInventories;

		public IReadOnlyDictionary<int, ValueTuple<PlotSlotDescription, int>> PlotKinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, CarDescription> Cars
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, HelicopterDescription> Helicopters
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, CarTrunkDescription> CarTrunks
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, HelicopterTrunkDescription> HelicopterTrunks
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, CargoDescription> Cargos
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, PlotSlotDescription> Plots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, GrenadeDescription> Grenades
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, StorageDescription> StorageInventories
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, PlotContainerDescription> PlotContainerInventories
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, DefenseBlockDescription> PlotBuildingDefenseBlocks
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<int, BuilderLootDescription> BuilderLootInventories
		{
			get
			{
				return null;
			}
		}

		public void AddPlotKinematicObjectsController(int id, ValueTuple<PlotSlotDescription, int> value)
		{
		}

		public void AddCar(int id, CarDescription description)
		{
		}

		public void AddHelicopter(int id, HelicopterDescription description)
		{
		}

		public void AddCarTrunk(int id, CarTrunkDescription description)
		{
		}

		public void AddHelicopterTrunk(int id, HelicopterTrunkDescription description)
		{
		}

		public void AddCargo(int id, CargoDescription description)
		{
		}

		public void AddPlot(int id, PlotSlotDescription description)
		{
		}

		public void AddGrenade(int id, GrenadeDescription description)
		{
		}

		public void AddStorageInventory(int id, StorageDescription description)
		{
		}

		public void AddPlotContainerInventory(int id, PlotContainerDescription description)
		{
		}

		public void AddPlotBuildingDefenseBlock(int id, DefenseBlockDescription description)
		{
		}

		public void AddBuilderLootInventory(int id, BuilderLootDescription description)
		{
		}

		public void Remove(int id)
		{
		}

		public void Clear()
		{
		}
	}
}
