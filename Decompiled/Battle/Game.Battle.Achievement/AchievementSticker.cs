using System;
using System.Runtime.CompilerServices;
using System.Text;
using Models.References.GlobalProgression;

namespace Game.Battle.Achievement;

public record AchievementSticker(string Id, ImprisonmentAwardItemDescription[] Rewards, AchievementStickerView View)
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

	public string Id { get; set; }

	public ImprisonmentAwardItemDescription[] Rewards { get; set; }

	public AchievementStickerView View { get; set; }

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
	public virtual bool Equals(AchievementSticker? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected AchievementSticker(AchievementSticker original)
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
