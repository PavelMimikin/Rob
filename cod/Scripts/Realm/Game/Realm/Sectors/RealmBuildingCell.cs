using System;
using Core;
using Game.Realm.SettlementBuilding;
using Models.References.SettlementBuilding;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[Serializable]
	public class RealmBuildingCell
	{
		[SerializeField]
		public Vector2Int WorldCoords;

		[SerializeField]
		public RealmBuildingsMarkerView Building;

		[SerializeField]
		public bool IsBurned;

		[SerializeField]
		public int[] Verticles;

		[SerializeField]
		public IdentifiedProperty<SettlementBuildingDescription> Description;
	}
}
