using System.Collections.Generic;
using Core;
using Models.References.Clan;
using UI;
using UnityEngine;

namespace Game.Global.Clan.RankDialog
{
	public class ClanRankDialogView : MonoBehaviour
	{
		[SerializeField]
		public TextLabel<string> Description;

		[field: SerializeField]
		public List<TabView<IdentifiedProperty<ClanRankDescription>>> Ranks { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Confirm { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Cancel { get; private set; }

		[field: SerializeField]
		public ClickButtonView Background { get; private set; }
	}
}
