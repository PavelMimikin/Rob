using System;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[Serializable]
	public class RealmCell
	{
		[SerializeField]
		public Vector2Int WorldCoords;

		[SerializeField]
		public Vector3 WorldPosition;

		[SerializeField]
		public int[] Verticles;

		[SerializeField]
		public int SettlementIndex;

		[SerializeField]
		public RealmCellView RealmCellView;

		[SerializeField]
		public RealmPopulationView RealmPopulationView;

		[SerializeField]
		public bool IsBurned;
	}
}
