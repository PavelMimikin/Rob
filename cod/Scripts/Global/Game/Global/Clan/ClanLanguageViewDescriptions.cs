using Core;
using Models.References.Clan;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.Clan
{
	public class ClanLanguageViewDescriptions : ViewDescriptions<ClanLanguageDescription, ClanLanguageViewDescription>
	{
		[field: SerializeField]
		public LocalizedString AnyLanguage { get; private set; }
	}
}
