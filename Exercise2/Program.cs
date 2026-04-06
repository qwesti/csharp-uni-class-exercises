
using System.Text;
using Exercise2;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

Console.OutputEncoding = Encoding.UTF8;

string input1 = File.ReadAllText("input-01.txt");
string maps_html = File.ReadAllText("google-maps.html");


List<Location> locations = new List<Location>();

foreach (string location in input1.Split(';').ToList())
{
    var a = location.Split(",").ToList();
    Location loc = new Location();
    loc.lat = float.Parse(a[0]);
    loc.lng = float.Parse(a[1]);
    locations.Add(loc);
}
maps_html = maps_html.Replace("var locations = [];", $"var locations = {JsonSerializer.Serialize(locations)};");

File.WriteAllText("new.html",maps_html);

Console.WriteLine(JsonSerializer.Serialize(locations));
Console.WriteLine(maps_html);
string input2 = File.ReadAllText("input-02.txt");
Console.WriteLine(input2);
string path = "input-02.txt";


List<Person> contacts = new List<Person>();
string content = File.ReadAllText(path);

Regex regex = new Regex(@"(?<name>[а-яА-Я]+)|(?<id>\d{6})|(?<tel>\+395 \d{1,3} \d{1,3} \d{1,3})");
MatchCollection matches = regex.Matches(content);

int index = 0;
contacts.Add(new Person());

foreach (Match match in matches)
{
    string name = match.Groups["name"].Value;
    string id = match.Groups["id"].Value;
    string phone = match.Groups["tel"].Value;

    if (name.Length > 0)
    {
        contacts[index].Name = name;
    }
    if (id.Length > 0)
    {
        contacts[index].Id = id;
    }
    if (phone.Length > 0)
    {
        contacts[index].Phone = phone;
    }

    if (contacts[index].Name.Length > 0 && contacts[index].Id.Length > 0 && contacts[index].Phone.Length > 0)
    {
        index++;
        contacts.Add(new Person());
    }
}

XElement xmlContacts = new XElement("Contacts");
foreach (var contact in contacts)
{
    XElement contactElement = new XElement("Contact",
        new XElement("Name", contact.Name),
        new XElement("ID", contact.Id),
        new XElement("Phone", contact.Phone)
    );
    xmlContacts.Add(contactElement);
}

xmlContacts.Save("contacts.xml");

Scene.Run();
