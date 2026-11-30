using System;
using AK.Wwise;
using Content.ContentWrappers;
using Core;
using Framework.Core.Identified;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[Serializable]
	public class EmotionViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ILoadedContentScope
	{
		[Serializable]
		public class EmotionAnimationReference : ISerializationCallbackReceiver, ILoadedContentScope
		{
			[SerializeField]
			private AssetReference _emotionAnimationPrecast;

			[SerializeField]
			private AssetReference _emotionAnimationCast;

			public NotInstantiateLoadedContent<AnimationClip> PrecastClip { get; private set; }

			public NotInstantiateLoadedContent<AnimationClip> CastClip { get; private set; }

			public ILoadedContent[] Content { get; private set; }

			public void OnBeforeSerialize()
			{
			}

			public void OnAfterDeserialize()
			{
			}
		}

		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public IdentifiedProperty<EmotionDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public bool Empty
		{
			get
			{
				return false;
			}
		}

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: SerializeField]
		public LocalizedString Name { get; private set; }

		[field: SerializeField]
		public int AnimationIndex { get; private set; }

		[field: SerializeField]
		public int SkinCenterAnimationIndex { get; private set; }

		[field: SerializeField]
		public Event StartEmotion { get; private set; }

		[field: SerializeField]
		public EmotionAnimationReference EmotionMan { get; private set; }

		[field: SerializeField]
		public EmotionAnimationReference EmotionWoman { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public ILoadedContent[] Content { get; private set; }

		public LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData)
		{
			return null;
		}

		public bool CanInteractWithSkin()
		{
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
