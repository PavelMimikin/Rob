using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Game.Battle.KillLogs;

public class KillLogsModel
{
	public record KillLog(string KillerName, Color KillerColor, string VictimName, Color VictimColor, KillLogIconSize IconSize, Sprite Icon, bool HasKnocked = false)
	{
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string KillerName { get; set; }

		public Color KillerColor
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public string VictimName { get; set; }

		public Color VictimColor
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public KillLogIconSize IconSize { get; set; }

		public Sprite Icon { get; set; }

		public bool HasKnocked { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(KillLog? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected KillLog(KillLog original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string KillerName, out Color KillerColor, out string VictimName, out Color VictimColor, out KillLogIconSize IconSize, out Sprite Icon, out bool HasKnocked)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			KillerName = null;
			KillerColor = default;
			VictimName = null;
			VictimColor = default;
			IconSize = default;
			Icon = null;
			HasKnocked = default;
		}
	}

	public readonly Queue<KillLog> KillLogs;
}
