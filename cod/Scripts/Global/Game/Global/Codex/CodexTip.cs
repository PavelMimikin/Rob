using System;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.Codex
{
	[Serializable]
	public struct CodexTip : ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceSprite _image;

		[field: SerializeField]
		public Text Title
		{
			[IsReadOnly]
			get;
			private set; }

		[field: SerializeField]
		public Text Description
		{
			[IsReadOnly]
			get;
			private set; }

		public ILoadedContent<Sprite> Image
		{
			[IsReadOnly]
			get;
			private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
