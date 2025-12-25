internal interface IAccountRepository
{
    Account? GetByUserId (int userId);
    void Add (Account account);
    int UpdateBalance(int userId, decimal deltaAmount);
    void SaveChanges();
}