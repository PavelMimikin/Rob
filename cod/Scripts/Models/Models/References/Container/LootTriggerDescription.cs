using System;
using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using Models.References.RobberAuthority;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class LootTriggerDescription : Identified
	{
		[CompilerGenerated]
		private readonly bool _003CCheckSolo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RobberAuthorityLevelDescription> _003CAuthorityLevelFunc_003Ek__BackingField;

		public bool CheckSolo
		{
			[CompilerGenerated]
			get
			{
				return _003CCheckSolo_003Ek__BackingField;
			}
		}

		public Func<RobberAuthorityLevelDescription> AuthorityLevelFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CAuthorityLevelFunc_003Ek__BackingField;
			}
		}

		public RobberAuthorityLevelDescription AuthorityLevel
		{
			get
			{
				return null;
			}
		}

		public LootTriggerDescription(string id, bool checkSolo, Func<RobberAuthorityLevelDescription> authorityLevelFunc)
			: base(null)
		{
		}
	}
}
