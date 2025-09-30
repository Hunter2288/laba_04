using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    class Room
    {
        private const int Capacity = 3;
        public List<Patient> Beds { get; private set; }
        public Room()
        {
            Beds = new List<Patient>();
        }
        public bool FreeOrNo()
        {
            return Beds.Count < Capacity;
        }
        public bool AddPatient(Patient patient)
        {
            if (FreeOrNo())
            {
                Beds.Add(patient);
                return true;
            }
            return false;
        }
        public void allPatient()
        {  
            foreach (var patient in Beds.OrderBy(p => p.Name))
            {
                Console.WriteLine(patient.Name);
            }
        }
    }
}
