using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.DataModels.PlaceholderModels
{
	public class StringPlaceholderModel : IPlaceholderModel, IEquatable<StringPlaceholderModel>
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

		public string Key { get; set; }

		public string Value { get; set; }

		public StringPlaceholderModel(string Key, string Value)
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
		public static bool operator !=(StringPlaceholderModel left, StringPlaceholderModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(StringPlaceholderModel left, StringPlaceholderModel right)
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
		public virtual bool Equals(StringPlaceholderModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StringPlaceholderModel([System.Runtime.CompilerServices.Nullable(1)] StringPlaceholderModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Key, out string Value)
		{
			Key = null;
			Value = null;
		}
	}
}
