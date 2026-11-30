using System;
using Tripolygon.UModelerX.Runtime;
using UnityEngine;

namespace Tripolygon.UModelerX.Editor.Modelings
{
	[Serializable]
	public abstract class ExtraPoolCommand<T, U> : UMXModelerCommandBase where T : EdExtraPool, IExtraPool<U> where U : struct
	{
		[SerializeField]
		public U[] BackupDatas;

		[SerializeField]
		public EdElemHeader[] BackupHeaders;

		[SerializeField]
		public bool[] BackupEnabled;

		[SerializeField]
		public U[] RestoreDatas;

		[SerializeField]
		public EdElemHeader[] RestoreHeaders;

		[SerializeField]
		public bool[] RestoreEnabled;

		protected abstract int[] KeyIDs { get; }

		protected T GetPool()
		{
			return null;
		}

		protected override bool OnRedo(UMXCommandContext commandContext)
		{
			return false;
		}

		protected void RecordRestoreData()
		{
		}

		protected void BackupExtraPoolData()
		{
		}

		private void RecordData(out U[] restoreDatas, out EdElemHeader[] restoreHeaders, out bool[] restoreEnabled)
		{
			restoreDatas = null;
			restoreHeaders = null;
			restoreEnabled = null;
		}

		private void RecordData(U[] restoreDatas, EdElemHeader[] restoreHeaders, bool[] restoreEnabled)
		{
		}

		private void RestoreData(U[] restoreDatas, EdElemHeader[] restoreHeaders, bool[] restoreEnabled)
		{
		}

		protected void UndoExtraPoolData()
		{
		}

		protected virtual void UpdateHint()
		{
		}
	}
}
