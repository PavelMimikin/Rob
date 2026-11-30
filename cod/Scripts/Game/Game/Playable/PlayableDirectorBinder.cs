using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Game.Playable
{
	[RequireComponent(typeof(PlayableDirector))]
	[ExecuteAlways]
	public class PlayableDirectorBinder : MonoBehaviour, ISerializationCallbackReceiver
	{
		[Serializable]
		public class Binding
		{
			public string TrackName;

			public Object BoundObject;
		}

		[SerializeField]
		private PlayableDirector _director;

		[SerializeField]
		private List<Binding> _bindings;

		private Dictionary<string, Object> _bindingMap;

		private PlayableAsset _playable;

		[ContextMenu("Sync")]
		public void SyncBindingsFromDirector()
		{
		}

		private void Update()
		{
		}

		private void ApplyBindings()
		{
		}

		private void InitializeMap()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private void Reset()
		{
		}
	}
}
