using Microsoft.EntityFrameworkCore;
internal class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _dbContext;
    public AccountRepository (AppDbContext dbContext) => _dbContext = dbContext;
    public Account? GetByUserId (int userId) => _dbContext.Accounts.FirstOrDefault(a => a.UserId == userId);
    public void Add (Account account) => _dbContext.Accounts.Add(account);
    public int UpdateBalance (int userId, decimal deltaAmount)
    {
        if (deltaAmount >= 0) return _dbContext.Database.ExecuteSqlRaw($"UPDATE Accounts SET Balance = Balance + {deltaAmount} WHERE UserId = {userId}");
        else return _dbContext.Database.ExecuteSqlRaw($"UPDATE Accounts SET Balance = Balance + {deltaAmount} WHERE UserId = {userId} AND Balance >= {-deltaAmount}");
    }
    public void SaveChanges() => _dbContext.SaveChanges();
}