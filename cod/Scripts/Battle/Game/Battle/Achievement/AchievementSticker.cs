using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.GlobalProgression;

namespace Game.Battle.Achievement
{
	public class AchievementSticker : IEquatable<AchievementSticker>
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

		public string Id { get; set; }

		public ImprisonmentAwardItemDescription[] Rewards { get; set; }

		public AchievementStickerView View { get; set; }

		public AchievementSticker(string Id, ImprisonmentAwardItemDescription[] Rewards, AchievementStickerView View)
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
		public static bool operator !=(AchievementSticker left, AchievementSticker right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(AchievementSticker left, AchievementSticker right)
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
		public virtual bool Equals(AchievementSticker other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AchievementSticker([System.Runtime.CompilerServices.Nullable(1)] AchievementSticker original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Id, out ImprisonmentAwardItemDescription[] Rewards, out AchievementStickerView View)
		{
			Id = null;
			Rewards = null;
			View = null;
		}
	}
}
