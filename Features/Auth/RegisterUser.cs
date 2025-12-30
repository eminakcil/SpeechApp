using MediatR;
using Microsoft.EntityFrameworkCore;
using SpeechApp.Data;
using SpeechApp.DTOs.Auth;
using SpeechApp.Models;
using SpeechApp.Models.Common;
using SpeechApp.Services.Auth;

namespace SpeechApp.Features.Auth;

public record RegisterCommand(string Username, string Password) : IRequest<IServiceResult>;

public class RegisterHandler(AppDbContext context, IPasswordHasher passwordHasher)
    : IRequestHandler<RegisterCommand, IServiceResult>
{
    public async Task<IServiceResult> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken
    )
    {
        var exists = await context.Users.AnyAsync(
            u => u.Username == request.Username,
            cancellationToken
        );
        if (exists)
            return Result<RegisterResponse>.Failure("Kullanıcı adı zaten kullanımda.", 409);

        var hashedPassword = passwordHasher.HashPassword(request.Password);
        var user = new User(request.Username, hashedPassword);

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return Result<RegisterResponse>.Success(
            new RegisterResponse("Kayıt başarılı.", user.Id),
            201
        );
    }
}
