using System;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[Serializable]
	public class RealmWorldCell
	{
		[SerializeField]
		public Vector2Int Coords;

		[SerializeField]
		public int[] NearestSectors;

		[SerializeField]
		public int[] NearestLocations;
	}
}
