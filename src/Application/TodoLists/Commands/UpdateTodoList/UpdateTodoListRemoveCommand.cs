using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Todo_App.Application.Common.Exceptions;
using Todo_App.Application.Common.Interfaces;
using Todo_App.Application.TodoItems.Commands.UpdateTodoItemRemove;
using Todo_App.Domain.Entities;

namespace Todo_App.Application.TodoLists.Commands.UpdateTodoList;
public record UpdateTodoListRemoveCommand : IRequest
{
    public int Id { get; init; }
}

public class UpdateTodoListRemoveCommandHandler : IRequestHandler<UpdateTodoListRemoveCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateTodoListRemoveCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Unit> Handle(UpdateTodoListRemoveCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TodoLists
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(TodoLists), request.Id);
        }

        entity.isActive = false;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
