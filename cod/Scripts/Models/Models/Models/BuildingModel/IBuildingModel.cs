using System.Collections.Generic;
using Models.Models.AccessEntity;
using Models.Models.BuildingDestroy;
using Models.Models.BuildingGroupLoots;
using Models.Models.BuildingInitialize;
using Models.Models.BuildingRandomCargos;
using Models.Models.BuildingResetTime;
using Models.Models.BuildingStaticCargos;
using Models.Models.Cameras;
using Models.Models.CopEquipBoxes;
using Models.Models.CumulativeChargers;
using Models.Models.LootNodes;
using Models.Models.LootObjectModel.Random;
using Models.Models.LootObjectModel.Static;
using Models.Models.SafeClosePanel;
using Models.Models.SafeDoor;
using Models.Models.SecurityAlarm;
using Models.Models.SecurityPanel;
using Models.Models.VigilantNpcs;
using Models.References.Building;

namespace Models.Models.BuildingModel
{
	public interface IBuildingModel
	{
		int Id { get; }

		LocationBuildingDescription Description { get; }

		BuildingResetTimeModel ResetTime { get; }

		CopEquipBoxesModel CopEquipBoxes { get; }

		IEnumerable<StaticLootObjectModel> StaticLootObjects { get; }

		IEnumerable<RandomLootObjectModel> RandomLootObjects { get; }

		IEnumerable<AccessEntityModel> AccessEntities { get; }

		CamerasModel CamerasModel { get; }

		BuildingInitializeModel InitializeModel { get; }

		BuildingDestroyModel DestroyModel { get; }

		VigilantNpcsModel VigilantNpcsModel { get; }

		LootNodesModel LootNodesModel { get; }

		SecurityPanelModel SecurityPanelModel { get; }

		BuildingGroupLootsModel GroupLootsModel { get; }

		BuildingStaticCargosModel StaticCargosModel { get; }

		BuildingRandomCargosModel RandomCargosModel { get; }

		SafeDoorModel SafeDoorModel { get; }

		SafeClosePanelModel SafeClosePanelModel { get; }

		SecurityAlarmModel SecurityAlarmModel { get; }

		CumulativeChargersModel CumulativeChargersModel { get; }
	}
}
