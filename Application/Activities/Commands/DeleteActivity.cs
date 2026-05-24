

using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class DeleteActivity
{
    public class Command : IRequest
    {
        public required string Id { get; set; }
    }

public class Handler(AppDbContext Context) : IRequestHandler<Command>
    {
        
    public async Task  Handle(Command request, CancellationToken cancellationToken)
    {
            var activity = await Context.Activities.FindAsync([request.Id], cancellationToken) ?? throw new Exception("Cannot find activity");
            Context.Activities.Remove(activity);
            await Context.SaveChangesAsync(cancellationToken);
        }
    }
}