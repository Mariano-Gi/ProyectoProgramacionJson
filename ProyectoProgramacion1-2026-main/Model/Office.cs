namespace MedicalScheduling
{
    public class Office
    {
        public int Number { get; set; }
        public int Floor { get; set; }
        public bool IsAvailable { get; set; }
        public Office()
        {
            Number = 0;
            Floor = 0;
            IsAvailable = true;
        }

        public Office(int number, int floor)
        {
            Number = number;
            Floor = floor;
            IsAvailable = true;
        }
    }
}