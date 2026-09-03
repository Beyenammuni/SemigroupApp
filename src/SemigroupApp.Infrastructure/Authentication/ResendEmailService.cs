using Resend;
using SemigroupApp.Application.Common.Interfaces;

namespace SemigroupApp.Infrastructure.Authentication;

public sealed class ResendEmailService(
    IResend resend)
    : IEmailService
{
    public async Task SendPasswordResetEmailAsync(
        string email,
        string resetToken,
        CancellationToken cancellationToken)
    {
        var resetUrl =
            $"https://localhost:7016/reset-password?token={Uri.EscapeDataString(resetToken)}";

        var message = new EmailMessage();

        message.From = "SemigroupApp <onboarding@resend.dev>";
        message.To.Add(email);
        message.Subject = "SemigroupApp şifrenizi sıfırlayın";

        message.HtmlBody = $"""
            <h2>Şifre Sıfırlama</h2>

            <p>SemigroupApp şifrenizi sıfırlama talebinde bulundunuz.</p>

            <p>
               Şifrenizi sıfırlamak için aşağıdaki bağlantıya tıklayın:
            </p>

            <p>
                <a href="{resetUrl}">
                    Şifre Sıfırla
                </a>
            </p>

            <p>
                Bu bağlantı 30 dakika sonra geçerliliğini yitirecektir.
            </p>

            <p>
                Eğer bu isteği siz yapmadıysanız, bu e-postayı güvenle görmezden gelebilirsiniz.
            </p>
            """;

        await resend.EmailSendAsync(
            message,
            cancellationToken);
    }
}

