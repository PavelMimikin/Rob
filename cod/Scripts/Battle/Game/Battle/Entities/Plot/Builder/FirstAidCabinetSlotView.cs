using System;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Builder
{
	[Serializable]
	public class FirstAidCabinetSlotView
	{
		[field: SerializeField]
		public int SlotId { get; private set; }

		[field: SerializeField]
		public Vector3 Position { get; private set; }

		[field: SerializeField]
		public Quaternion Rotation { get; private set; }

		public FirstAidCabinetSlotView()
		{
		}

		public FirstAidCabinetSlotView(int slotId, Vector3 position, Quaternion rotation)
		{
		}
	}
}
