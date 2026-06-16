namespace MedicalScheduling
{
    public class Specialty
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Specialty() 
        { 
            Id = 0; Name = ""; Description = ""; 
        }
        public Specialty(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}