using System.Collections.Generic;
using Cinemachine;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Battle.EntityModel.Door;
using Game.Battle.EntityModel.Plot.Builder;
using Game.Battle.EntityModel.Plot.Builder.Outbuilding;
using Game.Battle.EntityModel.VehicleBench;
using UnityEngine;
using Utils.Geometry;
using Utils.RenderersCullingSystem;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotOutbuildingView : MonoBehaviour
	{
		[SerializeField]
		public CarBenchView CarBenchView;

		[SerializeField]
		public HelicopterBenchView HelicopterBenchView;

		[SerializeField]
		public DoorEntityView[] Doors;

		[SerializeField]
		public KinematicObjectsControllerView[] KinematicObjectsControllers;

		[SerializeField]
		public LocationPlotBuilderPanelView BuilderPanelView;

		[SerializeField]
		public CinemachineVirtualCamera PresentationCamera;

		[SerializeField]
		public PlotDefenseBlockView DefenseBlockView;

		[SerializeField]
		public List<OrientedBoundingBoxData> GrassObbs;

		[SerializeField]
		public MethLaboratoryView MethLaboratoryView;

		[SerializeField]
		public List<AkRoom> AkRooms;

		[SerializeField]
		public List<AkRoomPortal> AkPortals;

		[SerializeField]
		public List<AkSurfaceReflector> AkSurfaceReflectors;

		[field: SerializeField]
		public List<RenderersCullingRoom> RenderersCullingRooms { get; private set; }

		[field: SerializeField]
		public List<int> StorageRoomIdsBySlotIndex { get; private set; }

		[field: SerializeField]
		public List<int> ShelvingRoomIdsBySlotIndex { get; private set; }

		[field: SerializeField]
		public List<int> FirstAidCabinetRoomIdsBySlotIndex { get; private set; }

		[field: SerializeField]
		public List<int> CargoWorkbenchRoomIdsBySlotIndex { get; private set; }

		[field: SerializeField]
		public List<int> CargoProductionRoomIdsBySlotIndex { get; private set; }

		[field: SerializeField]
		public List<int> CargoChargeRoomIdsBySlotIndex { get; private set; }

		[field: SerializeField]
		public List<int> CollectionTableRoomIdsBySlotIndex { get; private set; }

		public int GetRoomIdByStorageSlotIndex(int index)
		{
			return 0;
		}

		public int GetRoomIdByShelvingSlotIndex(int index)
		{
			return 0;
		}

		public int GetRoomIdByFirstAidCabinetSlotIndex(int index)
		{
			return 0;
		}

		public int GetRoomIdByCargoWorkbenchSlotIndex(int index)
		{
			return 0;
		}

		public int GetRoomIdByCargoProductionSlotIndex(int index)
		{
			return 0;
		}

		public int GetRoomIdByCargoChargeSlotIndex(int index)
		{
			return 0;
		}

		public int GetCollectionTableRoomId()
		{
			return 0;
		}
	}
}
