namespace DipLab;

public sealed class MemoryStore : IStorage
{
    public List<Reservation> Rows { get; } = new();
    public int Count() => Rows.Count;
    public void Save(Reservation row) => Rows.Add(row);
}
