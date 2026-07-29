using System;

namespace HospitalPatientManagementSystem
{
    public class Patient
    {

        public string ID { get; set; }
        public string Name { get; set; }
        public string Age { get; set; }
        public string Gender { get; set; }
        public string BloodType { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }   
        public string Disease { get; set; }
        public DateTime AdmissionDate { get; set; }

    }
}
