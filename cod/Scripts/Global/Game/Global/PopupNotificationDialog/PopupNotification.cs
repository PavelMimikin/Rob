using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.ModalDialog.DataModels;
using Models.References.Clan;

namespace Game.Global.PopupNotificationDialog
{
	public abstract class PopupNotification : IEquatable<PopupNotification>
	{
		public class Default : PopupNotification, IEquatable<Default>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public Default(long EndTs, long Duration, TextModel Text, Action Accept, Action Decline, SoundType SoundOnShow)
				: base(0L, 0L)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Default left, Default right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Default left, Default right)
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
			public sealed override bool Equals(PopupNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Default other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Default([System.Runtime.CompilerServices.Nullable(1)] Default original)
				: base(0L, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long EndTs, out long Duration, out TextModel Text, out Action Accept, out Action Decline, out SoundType SoundOnShow)
			{
				EndTs = default(long);
				Duration = default(long);
				Text = null;
				Accept = null;
				Decline = null;
				SoundOnShow = default(SoundType);
			}
		}

		public class Clan : PopupNotification, IEquatable<Clan>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public Clan(string Tag, string ClanId, string ClanName, string InvitingNickname, ClanEmblemDescription Emblem, int ReputationPoints, long EndTs, long Duration)
				: base(0L, 0L)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Clan left, Clan right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Clan left, Clan right)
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
			public sealed override bool Equals(PopupNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Clan other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Clan([System.Runtime.CompilerServices.Nullable(1)] Clan original)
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
				ReputationPoints = default(int);
				EndTs = default(long);
				Duration = default(long);
			}
		}

		public class PoliceReinforcement : PopupNotification, IEquatable<PoliceReinforcement>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public TextModel Text { get; set; }

			public Action Accept { get; set; }

			public Action Decline { get; set; }

			public PoliceReinforcement(long EndTs, long Duration, TextModel Text, Action Accept, Action Decline)
				: base(0L, 0L)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(PoliceReinforcement left, PoliceReinforcement right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PoliceReinforcement left, PoliceReinforcement right)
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
			public sealed override bool Equals(PopupNotification other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PoliceReinforcement other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PoliceReinforcement([System.Runtime.CompilerServices.Nullable(1)] PoliceReinforcement original)
				: base(0L, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out long EndTs, out long Duration, out TextModel Text, out Action Accept, out Action Decline)
			{
				EndTs = default(long);
				Duration = default(long);
				Text = null;
				Accept = null;
				Decline = null;
			}
		}

		public enum SoundType
		{
			Default = 0,
			Invite = 1
		}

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

		public long EndTs { get; set; }

		public long Duration { get; set; }

		protected PopupNotification(long EndTs, long Duration)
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
		public static bool operator !=(PopupNotification left, PopupNotification right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PopupNotification left, PopupNotification right)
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
		public virtual bool Equals(PopupNotification other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PopupNotification([System.Runtime.CompilerServices.Nullable(1)] PopupNotification original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long EndTs, out long Duration)
		{
			EndTs = default(long);
			Duration = default(long);
		}
	}
}
