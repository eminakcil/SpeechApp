using MediatR;
using Microsoft.EntityFrameworkCore;
using SpeechApp.Data;
using SpeechApp.Models.Common;

namespace SpeechApp.Features.Auth;

public record LogoutCommand(Guid UserId) : IRequest<IServiceResult>;

public class LogoutHandler(AppDbContext context) : IRequestHandler<LogoutCommand, IServiceResult>
{
    public async Task<IServiceResult> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await context.Users.FirstOrDefaultAsync(
            u => u.Id == request.UserId,
            cancellationToken
        );

        if (user == null)
            return Result<string>.Failure("Kullanıcı bulunamadı", 404);

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;

        await context.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Başarıyla çıkış yapıldı.");
    }
}
