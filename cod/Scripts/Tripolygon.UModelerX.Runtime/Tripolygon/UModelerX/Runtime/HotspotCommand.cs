using System;
using System.Collections.Generic;
using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public abstract class HotspotCommand : UMXCommand
	{
		[SerializeField]
		private UModelerXHotspot hotspot;

		[SerializeField]
		private List<HotspotLayout> hotspotBackupData;

		[ValidationNotNull]
		public UModelerXHotspot Hotspot
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual UMXCommandModificationType ModificationType
		{
			get
			{
				return UMXCommandModificationType.None;
			}
		}

		public virtual EdBuildHint BuildHint
		{
			get
			{
				return EdBuildHint.None;
			}
		}

		protected override void OnPreExecute()
		{
		}

		protected void BackupHotspot(int hotspotIndex)
		{
		}

		public virtual void BackupData()
		{
		}

		public virtual void RestoreData()
		{
		}

		protected void SetDirty()
		{
		}

		internal override void OnPostUndo()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}
	}
}
