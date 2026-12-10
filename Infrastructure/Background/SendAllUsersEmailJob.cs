using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace Infrastructure.Background;

public class SendAllUsersEmailJob(Database dbContext, IEmailSender emailSender) : IJob
{
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        var users = await dbContext.Users
            .Where(u => u.Email != null)
            .ToListAsync(cancellationToken);

        foreach (var user in users)
        {
            await emailSender.SendEmailAsync(
                user.Email!,
                "BookNest - Китобҳои нав!",
                $"Салом {user.UserName}! Ба BookNest ташриф биёред. Китобҳои нав ба китобхона илова шуданд. Китоби дӯстдоштаи худро пайдо кунед ва аз мутолиа лаззат баред!"
            );
        }
    }
}