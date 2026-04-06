using System.Text.Json;
using CSHARP_UPR4;

Contact c1 = new Contact()
{
    Name = "Ivan"
};
Contact c2 = new Contact()
{
    Name = "Sasho"
};
Contact c3 = new Contact()
{
    Name = null
};

ChatRoom room1 = new ChatRoom()
{
    Name = "Room1",
};

room1.Contacts.Add(c1);
room1.Contacts.Add(c2);
room1.Contacts.Add(c3);

room1.Messages.Add(new Message() { Author = "Ivan", Date = new DateTime(), IsEdited = false, Text = "Hello from Ivan" });
room1.Messages.Add(new Message() { Author = "Sasho", Date = new DateTime(), IsEdited = false, Text = "Hello from Sasho" });
room1.Messages.Add(new Message() { Author = "Sasho", Date = new DateTime(), IsEdited = false, Text = "Hello from Sasho 2" });
room1.Messages.Add(new Message() { Author = "Sasho", Date = new DateTime(), IsEdited = false, Text = "Hello Dudes" });
room1.Messages.Add(new Message() { Author = c3.Name, Date = new DateTime(), IsEdited = false, Text = $"Hello from {c3.Name}" });

Console.WriteLine("_______________________");
string json = JsonSerializer.Serialize(room1, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(json);

Console.WriteLine("_______________________");
var (Author, Text, Date, IsEdited) = room1.Messages.First();
Console.WriteLine("First Message");
Console.WriteLine(Author);
Console.WriteLine(Text);
Console.WriteLine(Date);
Console.WriteLine(IsEdited);

Console.WriteLine("_______________________");
var (SAuthor, SMessageCount, SMessage) = room1.GetMessageStatistics();
Console.WriteLine(SAuthor);
Console.WriteLine(SMessageCount);
Console.WriteLine(SMessage);



List<ChatRoom> rooms = new List<ChatRoom>();
do
{
    Console.WriteLine("_______________________");
    Console.WriteLine();
    Console.WriteLine("_______________________");
    Console.WriteLine();

    Console.WriteLine("Rooms");

    foreach (var room in rooms)
    {
        Console.WriteLine($"    Room: {room.Name}");
    }

    Console.WriteLine();

    Console.WriteLine("Menu commands:");
    Console.WriteLine("1: Add Room");
    Console.WriteLine("2: Select Room");
    Console.WriteLine("3: Remove Room");
    Console.WriteLine("4: Exit");

    string command = Console.ReadLine();
    int commandNum = int.Parse(command);

    switch (commandNum)
    {
        /*Add Room*/
        case 1:
            Console.WriteLine("Room Name");
            string roomName = Console.ReadLine();
            rooms.Add(new ChatRoom() { Name = roomName });
            break;
        /*Select Room*/
        case 2:
            Console.WriteLine("Room Name");
            string selectRoomName = Console.ReadLine();
            break;
        /*Remove Room*/
        case 3:
            Console.WriteLine("Room Name");
            string removeRoomName = Console.ReadLine();
            rooms.RemoveAll(x => x.Name == removeRoomName);
            break;
        /*Exit*/
        case 4:
            Environment.Exit(0);
            break;
    }
}
while (true);
