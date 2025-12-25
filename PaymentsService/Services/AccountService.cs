internal class AccountService
{
    private readonly IAccountRepository _accountRepository;
    public AccountService (IAccountRepository accountRepository) => _accountRepository = accountRepository;
    public bool CreateAccount (int userId)
    {
        if (_accountRepository.GetByUserId(userId) != null) return false;
        var account = new Account(0, userId, 0);
        _accountRepository.Add(account);
        _accountRepository.SaveChanges();
        return true;
    }
    public bool Deposit (int userId, decimal amount)
    {
        if (amount <= 0) return false;
        var result = _accountRepository.UpdateBalance(userId, amount);
        if (result == 0) return false;
        _accountRepository.SaveChanges();
        return true;
    }
    public decimal? GetBalance (int userId)
    {
        var account = _accountRepository.GetByUserId(userId);
        return account?.Balance;
    }
}