using System.Runtime.CompilerServices;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.Entities.FurnitureLoot;

public class FurnitureLootView : MonoBehaviour
{
	[field: SerializeField]
	public Transform MarkerRoot { get; private set; }

	[field: SerializeField]
	public TargetObjectView TargetObjectView { get; private set; }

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

	public void SetPosition(Vector3 position)
	{
	}
}
