using Core;
using Core.Updater;
using Game.Battle.Markers.Markers3D;
using Game.Battle.Markers.Markers3D.Models;
using Game.Global.Mail.Models;

namespace Game.Battle.EntityModel.Mailbox
{
	public class MailboxIndicationUpdater : IUpdater
	{
		private readonly Marker3DIconModel _markerModel;

		private readonly Marker3DIconModel _unreadMarkerModel;

		private readonly Markers3DModel _markersModel;

		private readonly MailIndicationModel _indicationModel;

		private bool? _wasHasNewMail;

		public MailboxIndicationUpdater(Marker3DIconModel markerModel, Marker3DIconModel unreadMarkerModel, Markers3DModel markersModel, MailIndicationModel indicationModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RemoveMarkers()
		{
		}
	}
}
