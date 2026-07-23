using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Fundamentals;

public class Person : object
{
	public Person()
	{
		System.Type typCurrent = typeof(Person);

		var properties =
			typCurrent
			.GetProperties()
			.Where(p => p.CanWrite)
			.ToList();

		foreach (var property in properties)
		{
			if (property.PropertyType == typeof(string))
			{
				property.SetValue(this, "NNN");
			}

			if (property.PropertyType == typeof(int))
			{
				property.SetValue(this, 20);
			}
		}
	}

	/// <summary>
	/// This is a property holding Person Age
	/// </summary>
	[System.ComponentModel.DisplayName("سن")]
	public int Age { get; set; }

	[System.ComponentModel.DisplayName("نام و نام خانوادگی")]
	public string Name { get; set; }

	[System.ComponentModel.DisplayName("کد پستی")]
	public int PostalCode { get; }

	[System.ComponentModel.DisplayName("شماره همراه")]
	public string CellPhone { get; set; }

	[System.ComponentModel.DisplayName("آدرس")]
	public string Address { get; }

	[System.ComponentModel.DisplayName("ثبت نام در تور")]
	public string RegisterInTour()
	{
		return ($"{Name} registered in a tour.");
	}

	[System.ComponentModel.DisplayName("مسافرت رفتن")]
	public string Travel()
	{
		return ($"{Name} starts a trip.");
	}

	[System.ComponentModel.DisplayName("استراحت کردن")]
	public string Sleep()
	{
		return ($"{Name} sleeped.");
	}

	[System.ComponentModel.DisplayName("معرفی کردن")]
	public string ShowInfo()
	{
		System.Text.StringBuilder oBuilder =
			new System.Text.StringBuilder();

		//oBuilder.Append($"{nameof(Name)}: {Name}".PadRight(20, ' '));
		//oBuilder.Append($"{nameof(Age)}: {Age.ToString()}".PadRight(20, ' '));
		//oBuilder.Append($"{nameof(Address)}: {Address}".PadRight(20, ' '));
		//oBuilder.Append($"{nameof(CellPhone)} : {CellPhone}".PadRight(30, ' '));
		//oBuilder.Append($"{nameof(PostalCode)}: {PostalCode.ToString()}".PadRight(20, ' '));

		var ReadableProperties =
			typeof(Person)
			.GetProperties()
			.Where(p => p.CanRead)
			.ToList();

		foreach ( var property in ReadableProperties)
		{
			object value = property.GetValue(this);

			oBuilder.Append($"{property.Name}: {value}".PadRight(20, ' '));
		}

		return (oBuilder.ToString());
	}
}
