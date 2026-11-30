using System.Collections.Generic;
using Cinemachine;
using Game.Battle.Entities.KinematicObjectsController.Views;
using Game.Battle.EntityModel.Door;
using UnityEngine;
using Utils.Geometry;

namespace Game.Battle.Entities.Plot.Builder
{
	public class PlotCompoundWallView : MonoBehaviour
	{
		[SerializeField]
		public DoorEntityView[] Doors;

		[SerializeField]
		public KinematicObjectsControllerView[] KinematicObjectsControllers;

		[SerializeField]
		public CinemachineVirtualCamera PresentationCamera;

		[SerializeField]
		public PlotDefenseBlockView DefenseBlockView;

		[SerializeField]
		public List<OrientedBoundingBoxData> GrassObbs;
	}
}
