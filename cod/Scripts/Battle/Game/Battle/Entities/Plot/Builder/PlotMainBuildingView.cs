using System.Collections.Generic;
using Cinemachine;
using Game.Battle.CustomizationInteraction;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Battle.Entities.Plot.PlotContainers.Views;
using Game.Battle.Entities.WindowBlinds;
using Game.Battle.EntityModel.Door;
using Game.Battle.EntityModel.Mailbox;
using Game.Battle.EntityModel.Plot;
using Game.Battle.EntityModel.Plot.Builder;
using Game.Battle.EntityModel.Plot.PlanningBoard;
using Game.Battle.EntityModel.VehicleBench;
using Game.Locations;
using UnityEngine;
using Utils.Geometry;
using Utils.RenderersCullingSystem;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotMainBuildingView : MonoBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		public LocationPlanningBoardView LocationPlanningBoardView;

		[SerializeField]
		public LocationMailboxView LocationMailboxView;

		[SerializeField]
		public CarBenchView CarBenchView;

		[SerializeField]
		public PlotContainerView[] PlotContainersView;

		[SerializeField]
		public DoorEntityView[] Doors;

		[SerializeField]
		public WindowBlindsView[] WindowBlinds;

		[SerializeField]
		public List<DoorWithBlindsView> DoorsWithBlinds;

		[SerializeField]
		public KinematicObjectsControllerView[] KinematicObjectsControllers;

		[SerializeField]
		public LocationPlotBuilderPanelView BuilderPanelView;

		[SerializeField]
		public LaptopView LaptopView;

		[SerializeField]
		public MoneyWorkbenchView MoneyWorkbenchView;

		[SerializeField]
		public CustomizationInteractionView CustomizationInteractionView;

		[SerializeField]
		public ParticleEffectView[] ParticleEffectViews;

		[SerializeField]
		public CinemachineVirtualCamera PresentationCamera;

		[SerializeField]
		public PlotDefenseBlockView DefenseBlockView;

		[SerializeField]
		public List<OrientedBoundingBoxData> GrassObbs;

		[SerializeField]
		public List<AkRoom> AkRooms;

		[SerializeField]
		public List<AkRoomPortal> AkPortals;

		[SerializeField]
		public List<AkSurfaceReflector> AkSurfaceReflectors;

		private readonly Dictionary<DoorEntityView, int> _doorsWithBlinds;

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
		public List<int> CollectionTableRoomIdsBySlotIndex { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		public bool TryGetWindowBlinds(DoorEntityView door, out int windowBlindsIndex)
		{
			windowBlindsIndex = default(int);
			return false;
		}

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

		public int GetCollectionTableRoomId()
		{
			return 0;
		}
	}
}
