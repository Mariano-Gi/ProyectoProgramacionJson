namespace MedicalScheduling
{
    public interface IAvailable
    {
        bool IsAvailable(DateTime date);
    }
}