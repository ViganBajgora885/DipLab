namespace DipLab;

public interface IStorage
{
    int Count();
    void Save(Reservation row);
}
