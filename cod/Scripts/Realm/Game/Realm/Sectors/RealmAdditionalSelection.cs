using System;
using UnityEngine;

namespace Game.Realm.Sectors
{
	[Serializable]
	public class RealmAdditionalSelection
	{
		[SerializeField]
		public RealmSelectionCellView Selection;

		[SerializeField]
		public Vector2Int WorldCoords;
	}
}
