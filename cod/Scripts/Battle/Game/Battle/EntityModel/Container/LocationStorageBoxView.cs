using System;
using Game.Battle.EntityModel.StorageBox.Views;
using UnityEngine;

namespace Game.Battle.EntityModel.Container
{
	[Serializable]
	public class LocationStorageBoxView
	{
		[SerializeField]
		public StorageBoxView View;

		[SerializeField]
		public int EntityId;
	}
}
