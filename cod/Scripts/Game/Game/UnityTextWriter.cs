using System.IO;
using System.Text;

namespace Game
{
	public class UnityTextWriter : TextWriter
	{
		private readonly StringBuilder _buffer;

		public override Encoding Encoding
		{
			get
			{
				return null;
			}
		}

		public override void Flush()
		{
		}

		public override void Write(string value)
		{
		}

		public override void Write(char value)
		{
		}

		public override void Write(char[] value, int index, int count)
		{
		}
	}
}
