using Content;
using Core;
using Framework.Core.Now;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class PartyBuffUpdater : BaseBuffUpdater
	{
		private readonly PartyBuffModel _partyBuffModel;

		private CodexBuffsDescription _buff;

		public PartyBuffUpdater(Transform buffParent, PartyBuffModel partyBuffModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}

		private static PercentBuffView.ModifierState GetModifierState(CodexBuffsDescription buff)
		{
			return PercentBuffView.ModifierState.Percent;
		}
	}
}
