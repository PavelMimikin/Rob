using System;
using ColorTheme;
using Core;
using Models.References.Party;
using UnityEngine;

namespace Game.Global.Party
{
	[Serializable]
	public class PartyMemberSlotColorDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		private IdentifiedProperty<PartyMemberSlotDescription> _identified;

		[field: SerializeField]
		public PaletteColor PartyMemberColor { get; private set; }

		public int Index { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
