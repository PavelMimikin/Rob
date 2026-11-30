using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.SecurityAlarm;
using Game.Global.SoundEmit;
using Models.Models.SecurityPanel;

namespace Game.Battle.Entities.Building.SecurityPanel
{
	public class SecurityPanelStatusViewUpdater : IStoppedUpdater
	{
		private readonly SecurityPanelEntityView _view;

		private readonly SecurityPanelModel _panelModel;

		private readonly IComponentInstantiateContent<SoundEmitterView> _content;

		private readonly SecurityPanelViewDescriptions _securityPanelViewDescriptions;

		private IDisposableContent<SoundEmitterView> _disposableContent;

		private bool _isHacked;

		public SecurityPanelStatusViewUpdater(SecurityPanelEntityView view, SecurityPanelModel panelModel, IComponentInstantiateContent<SoundEmitterView> content, SecurityPanelViewDescriptions securityPanelViewDescriptions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateHacked(bool isHacked)
		{
		}

		public void Stop()
		{
		}

		private void Dispose()
		{
		}
	}
}
