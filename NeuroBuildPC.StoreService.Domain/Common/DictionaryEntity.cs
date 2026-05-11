using System;
using System.Collections.Generic;
using System.Text;

namespace NeuroBuildPC.StoreService.Domain.Common;

public abstract class DictionaryEntity : AuditableEntity
{
	public void UpdateName(string newName, Guid adminId)
	{
		base.UpdateName(newName, adminId);
	}
}
