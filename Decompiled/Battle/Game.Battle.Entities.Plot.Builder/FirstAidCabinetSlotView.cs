using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Builder;

[Serializable]
public class FirstAidCabinetSlotView
{
	[field: SerializeField]
	public int SlotId { get; private set; }

	[field: SerializeField]
	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Quaternion Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FirstAidCabinetSlotView()
	{
	}

	public FirstAidCabinetSlotView(int slotId, Vector3 position, Quaternion rotation)
	{
	}
}
