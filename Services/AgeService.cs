namespace LiquorShop.Services;

// Simple service to remember if user confirmed they are 18+
// In a real shop this would be more secure, for assignment this is fine
public class AgeService
{
    // False by default -> user must confirm age first
    public bool IsVerified { get; private set; } = false;

    // Called when user clicks "I am 18+"
    public void Verify()
    {
        // Set the flag to true, indicating the user has confirmed they are 18+
        IsVerified = true;
    }
}