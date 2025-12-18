using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GHASTest.Module.BusinessObjects
{

	[DefaultClassOptions]
	public class TestObject(Session session) : BaseObject(session)
	{
		private string _Name;
		public string Name
		{
			get { return _Name; }
			set { SetPropertyValue<string>(nameof(Name), ref _Name, value); }
		}

		private DateTime _Date;
		public DateTime Date
		{
			get { return _Date; }
			set { SetPropertyValue<DateTime>(nameof(Date), ref _Date, value); }
		}

		private int _Count;
		public int Count
		{
			get { return _Count; }
			set { SetPropertyValue<int>(nameof(Count), ref _Count, value); }
		}
	}
}
