using System.Runtime.CompilerServices;
using Game.Global.UI.Map;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.VendorTree;

public class VendorTreeSettingsViewDescription : ScriptableObject
{
	[field: SerializeField]
	public MapViewDescription VendorTreeZoomViewDescription { get; private set; }

	[field: SerializeField]
	[field: TooltipIcon("Расстояние между нодами", null)]
	public Vector2 HalfDistanceBetweenNodes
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
}
