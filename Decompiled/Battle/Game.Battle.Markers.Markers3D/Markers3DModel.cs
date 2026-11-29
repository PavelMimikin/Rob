using System.Collections.Generic;
using Game.Battle.Markers.Markers3D.Models;

namespace Game.Battle.Markers.Markers3D;

public class Markers3DModel
{
	public HashSet<Marker3DModel> AddList { get; }

	public HashSet<Marker3DModel> RemoveList { get; }

	public bool HideAllMarkers { get; set; }

	public void Add(Marker3DModel model)
	{
	}

	public void Remove(Marker3DModel model)
	{
	}
}
