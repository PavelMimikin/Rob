using Core.Updater;
using Framework.Core.Now;
using Game.Global.ModalDialog;
using Models.Models.PrimitiveModel;

namespace Game.Battle.Prison.Rename
{
	public class RenameConfirmButtonCooldownUpdater : IUpdater
	{
		private readonly ModalDialogData _modalDialogData;

		private readonly IPrimitiveModel<long> _renameCooldownEndTs;

		private readonly INow _now;

		public RenameConfirmButtonCooldownUpdater(ModalDialogData modalDialogData, IPrimitiveModel<long> renameCooldownEndTs, INow now)
		{
		}

		public void Update()
		{
		}
	}
}
