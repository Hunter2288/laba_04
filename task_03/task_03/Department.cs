using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    class Department
    {
        public string Name { get; private set; }
        public List<Room> Rooms { get; private set; }
        public List<Patient> AllPatients { get; private set; }

        public Department(string name)
        {
            Name = name;
            Rooms = new List<Room>();
            AllPatients = new List<Patient>();

            for (int i = 0; i < 20; i++)
            {
                Rooms.Add(new Room());
            }
        }

        public bool FreePlaceF(Patient p)
        {
            foreach (var room in Rooms)
            {
                if (room.FreeOrNo())
                {
                    room.AddPatient(p);
                    AllPatients.Add(p);
                    return true;
                }
            }
            return false;
        }
        
    }
}
