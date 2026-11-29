using System;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot;

[Serializable]
public class LocationPlotSpotView
{
	public class Original : IDisposable
	{
		private readonly LocationPlotSpotView _parent;

		public Mesh[] Meshes { get; }

		public Original(LocationPlotSpotView parent)
		{
		}

		public void Reset()
		{
		}

		public void Dispose()
		{
		}
	}

	[SerializeField]
	public Transform PlotSpot;

	[SerializeField]
	public MeshFilter[] MeshFilters;

	[SerializeField]
	public MeshCollider MeshCollider;

	private Original _original;

	public Original GetOriginalMeshes()
	{
		return null;
	}

	public void Reset()
	{
	}

	public void Clear()
	{
	}
}
