using System.Runtime.CompilerServices;

namespace Models.Utils.Data.Option
{
	public class Option
	{
		[CompilerGenerated]
		private readonly byte _003CValue_003Ek__BackingField;

		private byte Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		protected Option(byte value)
		{
		}

		public static bool Match<TPolicy>(TPolicy a, TPolicy b) where TPolicy : Option
		{
			return false;
		}
	}
}
