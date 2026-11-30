using Content;
using Core;
using Framework.Core.Now;
using Game.Global.Chat;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public class ChatRestrictionBuffUpdater : BaseBuffUpdater
	{
		private readonly ChatRestrictionModel _chatRestrictionModel;

		private bool _isActive;

		public ChatRestrictionBuffUpdater(Transform buffParent, ChatRestrictionModel chatRestrictionModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
			: base(null, null, null, null, null, null)
		{
		}

		public override void Update()
		{
		}
	}
}
