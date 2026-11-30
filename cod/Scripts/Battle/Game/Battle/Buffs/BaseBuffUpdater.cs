using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Codex;
using Game.Global.UI;
using Game.UI;
using UnityEngine;

namespace Game.Battle.Buffs
{
	public abstract class BaseBuffUpdater : IUpdater
	{
		private readonly Transform _buffParent;

		private readonly CodexBuffsViewDescriptions _buffsViewDescriptions;

		private readonly IComponentInstantiateContent<PercentBuffView> _buffTemplate;

		private readonly INow _now;

		private IDisposableContent<PercentBuffView> _content;

		protected readonly ClickableItemsModel<CodexBuffsDescription> ClickableItemsModel;

		protected PercentBuffView _view
		{
			get
			{
				return null;
			}
		}

		protected BaseBuffUpdater(Transform buffParent, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, INow now, IRegisterDisposable registerDisposable)
		{
		}

		protected void UpdateContent(bool isActive, CodexBuffsDescription codexBuffsDescription)
		{
		}

		protected void UpdateProgress(long duration, long endTs, bool isIncrease)
		{
		}

		public abstract void Update();
	}
}
