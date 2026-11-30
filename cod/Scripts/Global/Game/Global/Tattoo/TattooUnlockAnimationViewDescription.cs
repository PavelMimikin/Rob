using System.Collections.Generic;
using Cinemachine;
using Content.ContentWrappers;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Timeline;

namespace Game.Global.Tattoo
{
	[CreateAssetMenu(fileName = "TattooUnlockAnimationViewDescription", menuName = "ScriptableObjects/ViewDescription/Prison/TattooUnlockAnimationViewDescription", order = 0)]
	public class TattooUnlockAnimationViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceT<TimelineAsset> _timelineAsset;

		[SerializeField]
		public List<CinemachineSmoothPath.Waypoint> Waypoints;

		[SerializeField]
		private AssetReferenceT<Texture2D> _maleSubsegmentMask;

		[SerializeField]
		private AssetReferenceT<Texture2D> _femaleSubsegmentMask;

		[field: SerializeField]
		[field: Range(1f, 16f)]
		public int SubsegmentCount { get; private set; }

		public NotInstantiateLoadedContent<TimelineAsset> TimelineAsset { get; private set; }

		public NotInstantiateLoadedContent<Texture2D> MaleSubsegmentMask { get; private set; }

		public NotInstantiateLoadedContent<Texture2D> FemaleSubsegmentMask { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
