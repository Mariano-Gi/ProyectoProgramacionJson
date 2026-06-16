using System;

namespace MedicalScheduling
{
    public abstract class Person
    {
        public int Id { get; set; }

        public string PhoneNumber { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Person(int id, string name, string email, string phoneNumber)
        {
            Id = id;
            PhoneNumber = phoneNumber;
            Name = name;
            Email = email;
        }
    }

}