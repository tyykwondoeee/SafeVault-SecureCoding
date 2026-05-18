public class UserController
{
    private readonly UserRepository _repo;

    public UserController(UserRepository repo)
    {
        _repo = repo;
    }

    public void Submit(string username, string email)
    {
        var safeUsername = InputSanitizer.SanitizeUsername(username);
        var safeEmail = InputSanitizer.SanitizeEmail(email);

        _repo.InsertUser(safeUsername, safeEmail);
    }
}
