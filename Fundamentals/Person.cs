using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Fundamentals;

public class Person:object
{
	[System.ComponentModel.DisplayName("سن")]
	public int Age { get; set; }

	[System.ComponentModel.DisplayName("نام و نام خانوادگی")]
	public string Name { get; set; }

	[System.ComponentModel.DisplayName("کد پستی")]
	public int PostalCode { get; }

	[System.ComponentModel.DisplayName("شماره همراه")]
	public string CellPhone{ get; set; }

	[System.ComponentModel.DisplayName("آدرس")]
	public string Address { get; }

	[System.ComponentModel.DisplayName("ثبت نام در تور")]
	public string RegisterInTour()
	{
		return ($"{Name} sleeped.");
	}

	[System.ComponentModel.DisplayName("مسافرت رفتن")]
	public string Travel(string destination)
	{
		return ($"{Name} starts a trip to {destination}");
	}

	[System.ComponentModel.DisplayName("استراحت کردن")]
	public string Sleep()
	{
		return ($"{Name} sleeped.");
	}
}
