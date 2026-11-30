using System.Collections.Generic;
using ColorTheme;
using UnityEngine;

namespace Game.Global.Party
{
	public class ColorPartyViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<PartyMemberSlotColorDescription> _partyMemberSlotColorDescriptions;

		public IReadOnlyDictionary<int, PaletteColor> PartyMemberSlotColors { get; private set; }

		[field: SerializeField]
		public PaletteColor SinglePlayerColor { get; private set; }

		[field: SerializeField]
		public PaletteColor InactiveMemberSlotColor { get; private set; }

		[field: SerializeField]
		public PaletteColor YourNicknameColor { get; private set; }

		[field: SerializeField]
		public PaletteColor PartyNicknameColor { get; private set; }

		[field: SerializeField]
		public PaletteColor InvitedNicknameColor { get; private set; }

		[field: SerializeField]
		public PaletteColor EmptyNicknameColor { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
