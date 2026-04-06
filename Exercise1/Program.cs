
using System.Text.Json;
using CSHARP_UPR1;

Triangle<int> triangle = new Triangle<int>();

bool canCreateTriangle = Triangle<int>.GetInstance(2, 2, 2, ref triangle);

Console.WriteLine($"Can Genearate: {canCreateTriangle}");
Console.WriteLine(JsonSerializer.Serialize(triangle));
Console.WriteLine($"Perimeter: {triangle.Perimeter()}");
Console.WriteLine($"Area: {triangle.Area()}");
Console.WriteLine($"Is Elipse: {triangle.IsElipse()}");

Console.WriteLine();
Console.WriteLine();

Triangle<int> triangle2 = new Triangle<int>();

bool canCreateTriangle2 = Triangle<int>.GetInstance(1, 2, 3, ref triangle2);

Console.WriteLine($"Can Genearate: {canCreateTriangle2}");
Console.WriteLine(JsonSerializer.Serialize(triangle2));
Console.WriteLine($"Perimeter: {triangle2.Perimeter()}");
Console.WriteLine($"Area: {triangle2.Area()}");
Console.WriteLine($"Is Elipse: {triangle2.IsElipse()}");