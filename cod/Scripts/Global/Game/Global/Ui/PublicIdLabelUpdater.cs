using System;
using Core.Updater;
using Game.Global.Settings;
using UI;

namespace Game.Global.UI
{
	public class PublicIdLabelUpdater : IUpdater
	{
		private readonly IChangeBufferValue<bool> _streamerMode;

		private readonly Action<string> _setPublicId;

		private readonly Text _hiddenInfoLabel;

		private readonly string _publicId;

		private bool _isStreamerMode;

		public PublicIdLabelUpdater(GlobalModel globalModel, Action<string> setPublicId, Text hiddenInfoLabel)
		{
		}

		public void Update()
		{
		}

		private void SetPublicId()
		{
		}
	}
}
