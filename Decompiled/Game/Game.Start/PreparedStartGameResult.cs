using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Models.Models;
using Network.Config;

namespace Game.Start;

public record PreparedStartGameResult(GameConfig GameConfig, SettingsModel Settings, References References, ValueFileStorage SettingsStorage)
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

	public GameConfig GameConfig { get; set; }

	public SettingsModel Settings { get; set; }

	public References References { get; set; }

	public ValueFileStorage SettingsStorage { get; set; }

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
	public virtual bool Equals(PreparedStartGameResult? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected PreparedStartGameResult(PreparedStartGameResult original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out GameConfig GameConfig, out SettingsModel Settings, out References References, out ValueFileStorage SettingsStorage)
	{
		GameConfig = null;
		Settings = null;
		References = null;
		SettingsStorage = null;
	}
}
