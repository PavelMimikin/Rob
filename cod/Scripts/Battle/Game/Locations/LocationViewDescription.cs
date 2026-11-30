using System;
using System.Collections.Generic;
using AK.Wwise;
using Content.ContentWrappers;
using Framework.Core.Identified;
using Game.Battle.Cinematic;
using Game.Battle.Entities.BreakableEffect;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Locations
{
	[Serializable]
	public class LocationViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		public enum VignetteStateType
		{
			Blue = 0,
			Yellow = 1
		}

		[SerializeField]
		private string _id;

		[SerializeField]
		private AssetReference _staticGeometry;

		[SerializeField]
		private AssetReference _randomStaticGeometry;

		[SerializeField]
		private AssetReference _introCinematic;

		[SerializeField]
		private BreakableEffectViewDescriptions _breakableEffects;

		[SerializeField]
		private List<AssetReference> _standaloneScenes;

		[SerializeField]
		private List<AssetReference> _mobileScenes;

		[SerializeField]
		public Event Ambience;

		private LoadedComponentContent<LocationIntroCinematicView> _loadedIntroCinematic;

		[field: SerializeField]
		public Switch LocationSwitch { get; private set; }

		[field: SerializeField]
		public VignetteStateType VignetteState { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public SceneContent<LocationScreenView>[] Scenes { get; private set; }

		public List<ILoadedContent> Loaded { get; private set; }

		public List<string> StandaloneGuids { get; private set; }

		public List<string> MobileGuids { get; private set; }

		public NotInstantiateLoadedContent<TextAsset> StaticGeometry { get; private set; }

		public NotInstantiateLoadedContent<TextAsset> RandomStaticGeometry { get; private set; }

		public BreakableEffectViewDescriptions BreakableEffectViewDescriptions
		{
			get
			{
				return null;
			}
		}

		public bool TryGetIntroCinematic(out LoadedComponentContent<LocationIntroCinematicView> introCinematic)
		{
			introCinematic = null;
			return false;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		private List<AssetReference> GetSceneReferenceList()
		{
			return null;
		}
	}
}
