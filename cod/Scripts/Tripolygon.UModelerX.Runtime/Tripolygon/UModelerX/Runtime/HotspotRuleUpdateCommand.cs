using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class HotspotRuleUpdateCommand : HotspotCommand
	{
		[SerializeField]
		public HotspotRule UpdateRule;

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		public override void BackupData()
		{
		}
	}
}
