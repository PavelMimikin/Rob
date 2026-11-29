using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers;

public class ProgressMarkerModel : IMarkerModel
{
	private readonly Func<float> _progress;

	public Marker Marker { get; }

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool ForceRemove { get; set; }

	public bool Loop => false;

	public float Progress => 0f;

	public ProgressMarkerModel(Marker marker, Vector3 position, Func<float> progress)
	{
	}
}
