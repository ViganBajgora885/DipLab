namespace DipLab;

public sealed class ReservationService : IBooking, IAdministration
{
    private readonly IPaymentPort payment;
    private readonly IStorage store;
    private readonly INotifier notifier;
    private readonly Seats seats = new();

    public Course Course { get; } = new();
    public Pricing Pricing { get; } = new();
    public IPaymentPort Payment => payment;
    public IStorage Store => store;
    public INotifier Notifier => notifier;

    public ReservationService()
        : this(new Card(), new MemoryStore(), new Sms())
    {
    }

    public ReservationService(IPaymentPort payment, IStorage store, INotifier notifier)
    {
        this.payment = payment ?? throw new ArgumentNullException(nameof(payment));
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        this.notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
    }

    public string Reserve(Student student)
    {
        if (!seats.Available(Course)) return "FULL";
        int total = Pricing.Price(student.Plan, Course.Fee);
        if (!payment.Charge(total)) return "DECLINED";
        var row = new Reservation(student.Name, Course.Title, total);
        seats.Take(Course);
        store.Save(row);
        notifier.Send(row);
        return "CONFIRMED";
    }

    public int Count() => store.Count();

    public void AddSeats(int number)
    {
        if (number <= 0) throw new ArgumentOutOfRangeException(nameof(number));
        Course.Seats += number;
    }
}
