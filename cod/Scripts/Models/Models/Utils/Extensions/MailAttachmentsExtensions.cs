using System.Collections.Generic;
using System.Text;
using Framework.Core.Identified;
using Models.Models.Mail;

namespace Models.Utils.Extensions
{
	public static class MailAttachmentsExtensions
	{
		public static void AppendToStringBuilder(this MailAttachments attachments, StringBuilder builder)
		{
		}

		private static void AppendSkins<T>(StringBuilder builder, string name, HashSet<T> skins) where T : IIdentified
		{
		}
	}
}
