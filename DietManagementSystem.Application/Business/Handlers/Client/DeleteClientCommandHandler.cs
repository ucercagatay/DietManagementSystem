using DietManagementSystem.Application.Business.Commands.Client;
using DietManagementSystem.Application.Business.Services.Client;
using DietManagementSystem.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DietManagementSystem.Application.Business.Handlers.Client;

public class DeleteClientCommandHandler : IRequestHandler<DeleteClientCommand , string>
{
    private readonly IUserService _userService;
    private readonly ApplicationDbContext _context;

    public DeleteClientCommandHandler(IUserService userService,ApplicationDbContext context)
    {
        _userService = userService;
        _context = context;
    }
    public async Task<string> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
    {
        var client = await _context.Clients.FindAsync(request.Id);
        var dietitian = await _context.Dietitians.FirstOrDefaultAsync(x => x.UserId == request.Dietitian.Id);
        if (client.DietitianId != dietitian.Id)
        {
            throw new Exception( "Bu kullanıcıyı silme yetkiniz yok");
        }

        var result = await _userService.DeleteUserAsync(request.Id);
        return result;
    }
}