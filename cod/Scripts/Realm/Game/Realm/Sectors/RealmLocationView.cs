using System.Collections.Generic;
using Core;
using Models.References.Location;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class RealmLocationView : MonoBehaviour, ISerializationCallbackReceiver
	{
		public IdentifiedProperty<LocationDescription> Location;

		private readonly HashSet<Vector2Int> _worldCoordsHash;

		private bool? _selectionEnabled;

		private Mesh _copyMesh;

		[field: SerializeField]
		public Vector3 MarkerWorldPosition { get; private set; }

		[field: SerializeField]
		public MeshFilter MeshFilter { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRenderer { get; private set; }

		[field: SerializeField]
		public MeshRenderer SelectionMeshRenderer { get; private set; }

		[field: SerializeField]
		public Mesh OriginalMesh { get; private set; }

		[field: SerializeField]
		public List<Vector2Int> WorldCoords { get; private set; }

		public bool Contains(Vector2Int value)
		{
			return false;
		}

		public void EnableSelection(bool enable)
		{
		}

		public void SetCellsColors(Color color)
		{
		}

		public void UpdateOutline(float outlineWidth, Color outlineColor)
		{
		}

		public void UpdateCells(float edgeWidth, Color edgeColor)
		{
		}

		private Mesh GetCopyMesh()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
