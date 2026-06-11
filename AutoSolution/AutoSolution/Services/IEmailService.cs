namespace AutoSolution.Services
{
    public interface IEmailService
    {
        Task SendInquiryAsync(string name, string email, string phone, string message);
    }
}
