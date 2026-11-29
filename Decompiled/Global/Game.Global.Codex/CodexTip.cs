using System;
using Content.ContentWrappers;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.Codex;

[Serializable]
public struct CodexTip : ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReferenceSprite _image;

	[field: SerializeField]
	public Text Title { get; private set; }

	[field: SerializeField]
	public Text Description { get; private set; }

	public ILoadedContent<Sprite> Image { get; private set; }

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
