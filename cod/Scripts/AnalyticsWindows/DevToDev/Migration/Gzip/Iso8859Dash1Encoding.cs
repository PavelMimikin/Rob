using System.Text;

namespace DevToDev.Migration.Gzip
{
	internal class Iso8859Dash1Encoding : Encoding
	{
		public override string WebName
		{
			get
			{
				return null;
			}
		}

		public static int CharacterCount
		{
			get
			{
				return 0;
			}
		}

		public override int GetBytes(char[] chars, int start, int count, byte[] bytes, int byteIndex)
		{
			return 0;
		}

		public override int GetChars(byte[] bytes, int start, int count, char[] chars, int charIndex)
		{
			return 0;
		}

		public override int GetByteCount(char[] chars, int index, int count)
		{
			return 0;
		}

		public override int GetCharCount(byte[] bytes, int index, int count)
		{
			return 0;
		}

		public override int GetMaxByteCount(int charCount)
		{
			return 0;
		}

		public override int GetMaxCharCount(int byteCount)
		{
			return 0;
		}
	}
}
