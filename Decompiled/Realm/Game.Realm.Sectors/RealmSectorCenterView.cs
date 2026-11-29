using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Models.References.Realm;
using UnityEngine;

namespace Game.Realm.Sectors;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RealmSectorCenterView : MonoBehaviour, ISerializationCallbackReceiver
{
	private readonly HashSet<Vector2Int> _worldCoordsHash;

	private bool? _selectionEnabled;

	private Mesh _copyMesh;

	[field: SerializeField]
	public IdentifiedProperty<SectorDescription> InsideSector { get; private set; }

	[field: SerializeField]
	public MeshFilter MeshFilter { get; private set; }

	[field: SerializeField]
	public Vector3 MarkerWorldPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public MeshRenderer MeshRenderer { get; private set; }

	[field: SerializeField]
	public MeshRenderer SelectionMeshRenderer { get; private set; }

	[field: SerializeField]
	public MeshRenderer BurnedMeshRenderer { get; private set; }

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

	public void SetBurned(bool burned, Color cellColor)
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
