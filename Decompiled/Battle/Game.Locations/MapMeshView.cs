using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Locations;

public class MapMeshView : MonoBehaviour
{
	[field: SerializeField]
	public Camera Camera { get; private set; }

	[field: SerializeField]
	public GameObject MarkersContainer { get; private set; }

	[field: SerializeField]
	public Vector2 VisualMargin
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
	public Renderer[] Renderers { get; set; }

	private void Awake()
	{
	}
}
