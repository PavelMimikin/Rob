using System;
using System.Collections.Generic;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Set;
using Models.Data;
using Models.Data.Mail;
using Models.Models.Mail;
using Models.References.Inventory;

namespace Models.Utils.Extensions
{
	public static class MailAttachmentsDataExtension
	{
		public static void Set(this MailAttachmentsData data, MailAttachments attachments)
		{
		}

		public static MailAttachments ToMailAttachments(this MailAttachmentsData data)
		{
			return null;
		}

		private static void AddValuesToSet<T>(ISetData<T> setData, HashSet<T> values)
		{
		}

		private static HashSet<T> ToSet<T>(ISetData<T> setData)
		{
			return null;
		}

		private static List<ValueTuple<InventoryItemDescription, int>> ToItemsList(IListData<ItemToSendData> items)
		{
			return null;
		}
	}
}
