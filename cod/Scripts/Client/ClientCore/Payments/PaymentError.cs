using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace ClientCore.Payments
{
	public abstract class PaymentError : IEquatable<PaymentError>
	{
		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class Error : PaymentError, IEquatable<Error>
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

			[System.Runtime.CompilerServices.NullableContext(0)]
			public Error(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Error left, Error right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Error left, Error right)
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
			public sealed override bool Equals(PaymentError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Error other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Error(Error original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
		}

		public class BannedError : PaymentError, IEquatable<BannedError>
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

			public string Slug { get; set; }

			public BannedError(string Slug, string Reason)
				: base((string)null)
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
			public static bool operator !=(BannedError left, BannedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(BannedError left, BannedError right)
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
			public sealed override bool Equals(PaymentError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(BannedError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected BannedError([System.Runtime.CompilerServices.Nullable(1)] BannedError original)
				: base((string)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Slug, out string Reason)
			{
				Slug = null;
				Reason = null;
			}
		}

		public class RejectedError : PaymentError, IEquatable<RejectedError>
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

			public string Slug { get; set; }

			public RejectedError(string Slug, string Reason)
				: base((string)null)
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
			public static bool operator !=(RejectedError left, RejectedError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RejectedError left, RejectedError right)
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
			public sealed override bool Equals(PaymentError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RejectedError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RejectedError([System.Runtime.CompilerServices.Nullable(1)] RejectedError original)
				: base((string)null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out string Slug, out string Reason)
			{
				Slug = null;
				Reason = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class StoreUnavailableError : PaymentError, IEquatable<StoreUnavailableError>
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

			[System.Runtime.CompilerServices.NullableContext(0)]
			public StoreUnavailableError(string Reason)
				: base((string)null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(StoreUnavailableError left, StoreUnavailableError right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(StoreUnavailableError left, StoreUnavailableError right)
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
			public sealed override bool Equals(PaymentError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(StoreUnavailableError other)
			{
				return false;
			}

			[CompilerGenerated]
			protected StoreUnavailableError(StoreUnavailableError original)
				: base((string)null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out string Reason)
			{
				Reason = null;
			}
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

		public string Reason { get; set; }

		protected PaymentError(string Reason)
		{
		}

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
		public static bool operator !=(PaymentError left, PaymentError right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(PaymentError left, PaymentError right)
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
		public virtual bool Equals(PaymentError other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PaymentError([System.Runtime.CompilerServices.Nullable(1)] PaymentError original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Reason)
		{
			Reason = null;
		}
	}
}
