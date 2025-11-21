namespace SistemaDecitas.Services
{
    public interface IEmailServices
    {
        void SendPasswordResetEmail(string toEmail, string body);
    }
}
