namespace OrderApplication.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IOrderRepository Orders { get; }
        Task<int> SaveAsync();
    }

}
