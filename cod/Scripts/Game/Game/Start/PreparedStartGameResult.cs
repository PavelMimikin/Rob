using System;
using System.Runtime.CompilerServices;
using System.Text;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Models.Models;
using Network.Config;

namespace Game.Start
{
	public class PreparedStartGameResult : IEquatable<PreparedStartGameResult>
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

		public GameConfig GameConfig { get; set; }

		public SettingsModel Settings { get; set; }

		public References References { get; set; }

		public ValueFileStorage SettingsStorage { get; set; }

		public PreparedStartGameResult(GameConfig GameConfig, SettingsModel Settings, References References, ValueFileStorage SettingsStorage)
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
		public static bool operator !=(PreparedStartGameResult left, PreparedStartGameResult right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PreparedStartGameResult left, PreparedStartGameResult right)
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
		public virtual bool Equals(PreparedStartGameResult other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PreparedStartGameResult([System.Runtime.CompilerServices.Nullable(1)] PreparedStartGameResult original)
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
}
