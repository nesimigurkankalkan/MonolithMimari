namespace DataAccessLayer
{
    public interface IUnitOfWork :IAsyncDisposable
    {
        void Commit();
        void Rollback();
    }
}
