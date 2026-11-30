using System;
using Core;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions.Character
{
	[Serializable]
	public class CharacterMaskHeadSettingsViewDescription : ISerializationCallbackReceiver
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<CharacterHeadDescription> HeadIdentified { get; private set; }

		[field: SerializeField]
		public Vector3 Position { get; private set; }

		[field: SerializeField]
		public Vector3 Scale { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
