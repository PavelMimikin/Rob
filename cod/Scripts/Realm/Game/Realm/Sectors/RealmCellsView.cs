using System.Collections.Generic;
using Core;
using Models.References;
using Models.References.Realm;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class RealmCellsView : MonoBehaviour, ISerializationCallbackReceiver
	{
		private readonly Dictionary<Vector2Int, RealmBuildingCell> _buildingsByWorldCoords;

		private readonly Dictionary<Vector2Int, RealmCell> _cellsByWorldCoords;

		private Material _copyMaterial;

		private Mesh _copyMesh;

		private bool? _selectionEnabled;

		[field: SerializeField]
		public IdentifiedProperty<SectorDescription> Sector { get; private set; }

		[field: SerializeField]
		public MeshFilter MeshFilter { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRenderer { get; private set; }

		[field: SerializeField]
		public MeshRenderer SelectionMeshRenderer { get; private set; }

		[field: SerializeField]
		public Mesh OriginalMesh { get; private set; }

		[field: SerializeField]
		public List<RealmCell> Cells { get; private set; }

		[field: SerializeField]
		public List<RealmBuildingCell> BuildingCells { get; private set; }

		[field: SerializeField]
		public RealmMapCanvas DetailCanvas { get; private set; }

		[field: SerializeField]
		public GameObject PopulationContainer { get; private set; }

		[field: SerializeField]
		public bool IsBurned { get; private set; }

		public RealmCell GetCell(SettlementDescription settlement)
		{
			return null;
		}

		public bool TryGetCell(Vector2Int worldCoords, out RealmCell result)
		{
			result = null;
			return false;
		}

		public bool TryGetBuilding(Vector2Int worldCoords, out RealmBuildingCell result)
		{
			result = null;
			return false;
		}

		public Vector3 GetCellWorldPosition(SettlementDescription settlement)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void SetCellsColors(RealmCellViewModel[] realmCellViewModels, Color buildingsColor)
		{
		}

		public void EnableSelection(bool enable)
		{
		}

		public void UpdateOutline(float outlineWidth, Color outlineColor)
		{
		}

		public void UpdateCells(float edgeWidth, Color edgeColor)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private Mesh GetCopyMesh()
		{
			return null;
		}

		private void OnDestroy()
		{
		}
	}
}
