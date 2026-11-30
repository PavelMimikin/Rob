using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.ModalDialog.DataModels.PlaceholderModels
{
	public class IntPlaceholderModel : IPlaceholderModel, IEquatable<IntPlaceholderModel>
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

		public int Value { get; set; }

		public IntPlaceholderModel(string Key, int Value)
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
		public static bool operator !=(IntPlaceholderModel left, IntPlaceholderModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(IntPlaceholderModel left, IntPlaceholderModel right)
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
		public virtual bool Equals(IntPlaceholderModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected IntPlaceholderModel([System.Runtime.CompilerServices.Nullable(1)] IntPlaceholderModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Key, out int Value)
		{
			Key = null;
			Value = default(int);
		}
	}
}
