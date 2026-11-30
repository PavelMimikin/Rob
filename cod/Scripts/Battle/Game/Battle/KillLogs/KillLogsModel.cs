using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.KillLogs
{
	public class KillLogsModel
	{
		public class KillLog : IEquatable<KillLog>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected virtual Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public string KillerName { get; set; }

			public Color KillerColor { get; set; }

			public string VictimName { get; set; }

			public Color VictimColor { get; set; }

			public KillLogIconSize IconSize { get; set; }

			public Sprite Icon { get; set; }

			public bool HasKnocked { get; set; }

			public KillLog(string KillerName, Color KillerColor, string VictimName, Color VictimColor, KillLogIconSize IconSize, Sprite Icon, bool HasKnocked = false)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			public override string ToString()
			{
				return null;
			}

			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			protected virtual bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(KillLog left, KillLog right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(KillLog left, KillLog right)
			{
				return false;
			}

			[CompilerGenerated]
			public override int GetHashCode()
			{
				return 0;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public override bool Equals(object obj)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(KillLog other)
			{
				return false;
			}

			[CompilerGenerated]
			protected KillLog([System.Runtime.CompilerServices.Nullable(1)] KillLog original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string KillerName, out Color KillerColor, out string VictimName, out Color VictimColor, out KillLogIconSize IconSize, out Sprite Icon, out bool HasKnocked)
			{
				//IL_0004: Unknown result type (might be due to invalid IL or missing references)
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				KillerName = null;
				KillerColor = default(Color);
				VictimName = null;
				VictimColor = default(Color);
				IconSize = default(KillLogIconSize);
				Icon = null;
				HasKnocked = default(bool);
			}
		}

		public readonly Queue<KillLog> KillLogs;
	}
}
