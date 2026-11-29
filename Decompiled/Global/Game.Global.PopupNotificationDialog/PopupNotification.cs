using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog.DataModels;
using Models.References.Clan;

namespace Game.Global.PopupNotificationDialog;

public abstract record PopupNotification(long EndTs, long Duration)
{
	public record Default(long EndTs, long Duration, TextModel Text, Action Accept, Action Decline, SoundType SoundOnShow) : PopupNotification(0L, 0L)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public TextModel Text { get; set; }

		public Action Accept { get; set; }

		public Action Decline { get; set; }

		public SoundType SoundOnShow { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Default? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Default(Default original)
			: base(0L, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long EndTs, out long Duration, out TextModel Text, out Action Accept, out Action Decline, out SoundType SoundOnShow)
		{
			EndTs = default;
			Duration = default;
			Text = null;
			Accept = null;
			Decline = null;
			SoundOnShow = default;
		}
	}

	public record Clan(string Tag, string ClanId, string ClanName, string InvitingNickname, ClanEmblemDescription Emblem, int ReputationPoints, long EndTs, long Duration) : PopupNotification(0L, 0L)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public string Tag { get; set; }

		public string ClanId { get; set; }

		public string ClanName { get; set; }

		public string InvitingNickname { get; set; }

		public ClanEmblemDescription Emblem { get; set; }

		public int ReputationPoints { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(Clan? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Clan(Clan original)
			: base(0L, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Tag, out string ClanId, out string ClanName, out string InvitingNickname, out ClanEmblemDescription Emblem, out int ReputationPoints, out long EndTs, out long Duration)
		{
			Tag = null;
			ClanId = null;
			ClanName = null;
			InvitingNickname = null;
			Emblem = null;
			ReputationPoints = default;
			EndTs = default;
			Duration = default;
		}
	}

	public record PoliceReinforcement(long EndTs, long Duration, TextModel Text, Action Accept, Action Decline) : PopupNotification(0L, 0L)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public TextModel Text { get; set; }

		public Action Accept { get; set; }

		public Action Decline { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(PoliceReinforcement? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PoliceReinforcement(PoliceReinforcement original)
			: base(0L, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long EndTs, out long Duration, out TextModel Text, out Action Accept, out Action Decline)
		{
			EndTs = default;
			Duration = default;
			Text = null;
			Accept = null;
			Decline = null;
		}
	}

	public enum SoundType
	{
		Default,
		Invite
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	public long EndTs { get; set; }

	public long Duration { get; set; }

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
	public virtual bool Equals(PopupNotification? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PopupNotification(PopupNotification original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long EndTs, out long Duration)
	{
		EndTs = default;
		Duration = default;
	}
}
