using System;
using Game.Battle.EntityModel.BreakableColliderSet;
using UnityEngine;

namespace Game.Battle.Entities.Door.Views
{
	[Serializable]
	public class DoorPartView
	{
		[field: SerializeField]
		public BreakableColliderView BreakableColliderView { get; private set; }
	}
}
