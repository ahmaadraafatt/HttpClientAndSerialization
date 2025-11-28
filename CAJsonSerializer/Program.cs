using System.Text.Json;
using Newtonsoft.Json;

namespace CAJsonSerializer
{
    class Program
    {
        static void Main(string[] args)
        {
            var e1 = new Employee
            {
                Id = 777,
                Fname = "Ahmed",
                Lname = "Raafat",
                Benefits = { "Pension", "Health Insurance" }
            };

            // Newtonsoft
            Console.WriteLine("Serialize using Newtonsoft.Json");
            var jsonNewtonsoft = SerializeUsingNewtonsoft(e1);
            Console.WriteLine(jsonNewtonsoft);

            var e2 = DeserializeUsingNewtonsoft(jsonNewtonsoft);

            // System.Text.Json
            Console.WriteLine("\nSerialize using System.Text.Json");
            var jsonSystemText = SerializeUsingSystemText(e1);
            Console.WriteLine(jsonSystemText);

            var e3 = DeserializeUsingSystemText(jsonSystemText);

            Console.ReadKey();
        }

        // Newtonsoft
        static string SerializeUsingNewtonsoft(Employee employee)
        {
            return JsonConvert.SerializeObject(employee, Formatting.Indented);
        }

        static Employee DeserializeUsingNewtonsoft(string json)
        {
            return JsonConvert.DeserializeObject<Employee>(json);
        }

        // System.Text.Json
        static string SerializeUsingSystemText(Employee employee)
        {
            return System.Text.Json.JsonSerializer.Serialize(employee,
                new JsonSerializerOptions { WriteIndented = true });
        }

        static Employee DeserializeUsingSystemText(string json)
        {
            return System.Text.Json.JsonSerializer.Deserialize<Employee>(json);
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
        public List<string> Benefits { get; set; } = new List<string>();
    }
}
