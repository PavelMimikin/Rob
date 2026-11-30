using Core.Updater;
using Framework.Core.Now;
using Game.Global.ModalDialog.Button;
using UI;

namespace Game.Global.ContextActions
{
	public class ContextButtonWithCooldownUpdater : IUpdater
	{
		private readonly GeneralContextActionRules _contextActionRules;

		private readonly INow _now;

		private readonly ButtonView _button;

		private readonly IText _text;

		private readonly Text<long> _textWithTimer;

		public ContextButtonWithCooldownUpdater(GeneralContextActionRules contextActionRules, INow now, ButtonView button, IText text, Text<long>.ReadOnly textWithTimer)
		{
		}

		public void Update()
		{
		}
	}
}
