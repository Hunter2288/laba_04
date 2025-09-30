using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_03
{
    class Doctor : Person
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public List<Patient> Patients { get; private set; }

        public Doctor(string firstName, string lastName)
            : base(firstName + " " + lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            Patients = new List<Patient>();
        }

        public void AddPatient(Patient pat)
        {
            this.Patients.Add(pat);
        }
    }
}
