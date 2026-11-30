using Content.ContentWrappers;
using Core.Updater;
using Game.Common;

namespace Game.Global.VoiceChat
{
	public class VoiceChatGlobalUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenLoadedContent;

		private IUpdater[] _updaters;

		public VoiceChatGlobalUpdater(GlobalModel globalModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenLoadedContent)
		{
		}

		public void Update()
		{
		}
	}
}
