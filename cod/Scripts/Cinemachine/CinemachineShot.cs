using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public sealed class CinemachineShot : PlayableAsset, IPropertyPreview
{
	public string DisplayName;

	public ExposedReference<CinemachineVirtualCameraBase> VirtualCamera;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Playable);
	}

	public void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
	}
}
