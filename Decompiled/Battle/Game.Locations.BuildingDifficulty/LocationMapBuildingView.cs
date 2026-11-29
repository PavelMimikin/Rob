using System;
using UnityEngine;

namespace Game.Locations.BuildingDifficulty;

[Serializable]
public class LocationMapBuildingView
{
	[SerializeField]
	private int _id;

	[SerializeField]
	private MapBuildingView _view;

	public int Id => 0;

	public MapBuildingView View => null;

	public LocationMapBuildingView(int id, MapBuildingView view)
	{
	}
}
