using System;
using Models.Models.RealmInfoSource;

namespace Game.Global
{
	public class RealmInfoSourceModel : IRealmInfoSourceModel
	{
		private bool _isRealmInfoChangedTick;

		private RealmInfoSource _changedSources { get; set; }

		private RealmInfoSource _sources { get; set; }

		[Obsolete("For cheatManager manager only! Use IsReady and IsChanged methods instead.")]
		public RealmInfoSource Sources
		{
			get
			{
				return RealmInfoSource.None;
			}
		}

		public void UpdateState(bool isRealmInfoChangedTick, RealmInfoSource sources = RealmInfoSource.None, RealmInfoSource changedSources = RealmInfoSource.None)
		{
		}

		public bool IsReady(RealmInfoSource source)
		{
			return false;
		}

		public bool IsChanged(RealmInfoSource source)
		{
			return false;
		}
	}
}
