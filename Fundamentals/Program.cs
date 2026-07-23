// First step - we need type!
using Fundamentals;
using System.Text;

Person oPerson = new Person();

System.Type typClassType = typeof(Person);
System.Type typObjectType = oPerson.GetType();

System.Console.WriteLine("Properties of Person (Listed from Class Type):");
foreach (var property in typClassType.GetProperties())
{
	System.Console.WriteLine(property.Name);
}

Utilities.WriteEmptyLines(3);

System.Console.WriteLine("Properties of Person (Listed from object Type):");
foreach (var property in typObjectType.GetProperties())
{
	System.Console.WriteLine(property.Name);
}

Utilities.WriteEmptyLines(3);

System.Console.WriteLine("Properties of Person in details:");
foreach (var property in typObjectType.GetProperties())
{
	System.Text.StringBuilder oBuilder = new System.Text.StringBuilder();
	oBuilder.Append($"Name: {property.Name}".PadRight(20, ' '));
	oBuilder.Append($"Readable: {property.CanRead}".PadRight(20, ' '));
	oBuilder.Append($"Writeable: {property.CanWrite}".PadRight(20, ' '));

	System.Console.WriteLine(oBuilder.ToString());
}

Utilities.WriteEmptyLines(3);

// Using Reflection for Default Value
System.Console.WriteLine(oPerson.ShowInfo());

Utilities.WriteEmptyLines(3);
