# CAHttpClientJson

A simple C# console application demonstrating how to consume REST APIs using `HttpClient`  
and how to deserialize JSON data using `System.Text.Json`.

## Overview
The program sends an HTTP GET request to the test API:

https://jsonplaceholder.typicode.com/todos

markdown
Copy code

It retrieves a JSON list of Todo items, deserializes it into a strongly typed `List<Todo>`,  
and prints each item in a formatted way on the console.

---

## Features
- Proper usage of a static `HttpClient` instance.
- HTTP status code validation using `HttpResponseMessage`.
- JSON deserialization using `ReadFromJsonAsync<T>()`.
- Structured exception handling for:
  - `HttpRequestException` (network/connection issues)
  - `JsonException` (serialization/deserialization issues)
  - `Exception` (any unexpected errors)
- A simple `Todo` model with a custom `ToString()` override.

---

## How to Run
1. Open the project in Visual Studio, Rider, or VS Code.
2. Make sure you have .NET 6 or later installed.
3. Run the application using:
dotnet run

csharp
Copy code
4. The fetched TODO items will appear in the console output.

---

## Todo Model
```csharp
public class Todo
{
 public int Id { get; set; }
 public int UserId { get; set; }
 public string Title { get; set; }
 public bool Completed { get; set; }

 public override string ToString()
 {
     return $"\n [{Id} - UserId: {UserId}] -  {Title} {(Completed ? "completed" : "not completed")}";
 }
}
Example Output
csharp
Copy code
[1 - UserId: 1] - delectus aut autem not completed
[2 - UserId: 1] - quis ut nam facilis et officia qui not completed
[3 - UserId: 1] - fugiat veniam minus not completed
...
Why This Project Matters
This small project helps you understand:

How to consume REST APIs in C#

How to work with JSON serialization/deserialization

How to apply async/await in real-world scenarios

How to handle API responses safely and correctly

Future Enhancements
You can extend the project by adding:

POST, PUT, DELETE requests

Logging with built-in .NET logging

CancellationToken support

Request timeout handling

Retry policies using Polly
