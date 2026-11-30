using Core;
using Models.References.Clan;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	public class ClanLogTypeViewDescriptions : ViewDescriptions<ClanLogTypeDescription, ClanLogTypeViewDescription>
	{
		[field: SerializeField]
		public LocalizedString Won { get; private set; }

		[field: SerializeField]
		public LocalizedString Lost { get; private set; }

		[field: SerializeField]
		public LocalizedString Associate { get; private set; }
	}
}
