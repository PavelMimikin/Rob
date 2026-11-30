using System;
using Content.ContentWrappers;
using Kefir.InspectorAttributes;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class TattooGradeViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		private AssetReferenceSprite _icon;

		[field: SerializeField]
		public TattooPartType TattooPartState { get; private set; }

		[field: SerializeField]
		public RarityItem Rare { get; private set; }

		[field: TooltipIcon("Угол поворота персонажа, задается в градусах", null)]
		[field: SerializeField]
		public float Rotation { get; private set; }

		[field: TooltipIcon("Временно делать персонажа лысым, пока показываем это тату (чтобы было видно тату на голове)", null)]
		[field: SerializeField]
		public bool ForceBald { get; private set; }

		public NotInstantiateLoadedContent<Sprite> Sprite { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
