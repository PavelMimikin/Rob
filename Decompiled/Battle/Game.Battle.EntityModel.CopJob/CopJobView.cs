using System.Runtime.CompilerServices;
using Core;
using Game.Battle.Entities.Player.Talks;
using Game.Battle.Target;
using UnityEngine;

namespace Game.Battle.EntityModel.CopJob;

public class CopJobView : MonoBehaviour
{
	[SerializeField]
	private IdentifiedProperty<TalkDescription> _talkDescription;

	[field: SerializeField]
	public Transform MarkerRoot { get; private set; }

	[field: SerializeField]
	public Vector3 MapMarkerPosition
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
	public TargetObjectView TargetObjectView { get; private set; }

	[field: SerializeField]
	public TalkDialogSceneView TalkDialogSceneView { get; private set; }

	public TalkDescription Talk => null;

	private void OnDrawGizmosSelected()
	{
	}
}
