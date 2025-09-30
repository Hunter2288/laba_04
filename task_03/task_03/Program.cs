namespace task_03
{
    abstract class Person
    {
        public string Name { get; protected set; }
        protected Person(string name) => Name = name;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Department> dep = new List<Department>();
            List<Doctor> doc = new List<Doctor>();
            while (true)
            {
                string input = Console.ReadLine()!;
                if (input == "Output")
                {
                    break;
                }
                else
                {
                    string[] arr = input.Split();
                    if (!dep.Any(d => d.Name == arr[0]))
                    {
                        Department d = new Department(arr[0]);
                        dep.Add(d);
                    }
                    if (!doc.Any(d => d.FirstName == arr[1] && d.LastName == arr[2]))
                    {
                        Doctor d = new Doctor(arr[1], arr[2]);
                        doc.Add(d);
                    }
                    Patient p = new Patient(arr[3]);
                    var department = dep.First(d => d.Name == arr[0]);
                    if (department.FreePlaceF(p))
                    {
                        var doctor = doc.First(d => d.FirstName == arr[1] && d.LastName == arr[2]);
                        doctor.AddPatient(p);
                    }
                    else
                    {
                        Console.WriteLine("No free place in department");
                    }
                }
            }

            while (true)
            {
                string command = Console.ReadLine()!;
                if (command == "End")
                {
                    break;
                }
                string[] parts = command.Split();
                if (parts.Length == 1)
                {
                    var department = dep.First(d => d.Name == parts[0]);
                    foreach (var pat in department.AllPatients)
                    {
                        Console.WriteLine(pat.Name);
                    }
                }
                else if (parts.Length == 2 && int.TryParse(parts[1], out int roomNumber))
                {
                    Department department = dep.FirstOrDefault(d => d.Name == parts[0])!;
                    if (department != null && roomNumber >= 1 && roomNumber <= department.Rooms.Count)
                    {
                        Room room = department.Rooms[roomNumber - 1];
                        room.allPatient();
                    }
                }
                else if (parts.Length == 2)
                {
                    Doctor doctor = doc.FirstOrDefault(d => d.FirstName == parts[0] && d.LastName == parts[1])!;
                    if (doctor != null)
                    {
                        foreach (var patient in doctor.Patients.OrderBy(p => p.Name))
                        {
                            Console.WriteLine(patient.Name);
                        }
                    }
                }


            }
        }
    }
}
