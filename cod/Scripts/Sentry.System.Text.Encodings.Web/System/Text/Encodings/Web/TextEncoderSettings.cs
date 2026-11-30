using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Unicode;

namespace System.Text.Encodings.Web
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class TextEncoderSettings
	{
		[CompilerGenerated]
		private sealed class _003CGetAllowedCodePoints_003Ed__14 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private int _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public TextEncoderSettings _003C_003E4__this;

			private int _003Ci_003E5__2;

			int IEnumerator<int>.Current
			{
				[DebuggerHidden]
				get
				{
					return 0;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetAllowedCodePoints_003Ed__14(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<int> IEnumerable<int>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private AllowedBmpCodePointsBitmap _allowedCodePointsBitmap;

		public TextEncoderSettings()
		{
		}

		public TextEncoderSettings(TextEncoderSettings other)
		{
		}

		public TextEncoderSettings(params UnicodeRange[] allowedRanges)
		{
		}

		public virtual void AllowCharacter(char character)
		{
		}

		public virtual void AllowCharacters(params char[] characters)
		{
		}

		public virtual void AllowCodePoints(IEnumerable<int> codePoints)
		{
		}

		public virtual void AllowRange(UnicodeRange range)
		{
		}

		public virtual void AllowRanges(params UnicodeRange[] ranges)
		{
		}

		public virtual void Clear()
		{
		}

		public virtual void ForbidCharacter(char character)
		{
		}

		public virtual void ForbidCharacters(params char[] characters)
		{
		}

		public virtual void ForbidRange(UnicodeRange range)
		{
		}

		public virtual void ForbidRanges(params UnicodeRange[] ranges)
		{
		}

		[IteratorStateMachine(typeof(_003CGetAllowedCodePoints_003Ed__14))]
		public virtual IEnumerable<int> GetAllowedCodePoints()
		{
			return null;
		}

		internal ref AllowedBmpCodePointsBitmap GetAllowedCodePointsBitmap()
		{
			throw null;
		}
	}
}
