
using AutoMapper;
using Domain;
using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class EditActivity

{
    public class Command : IRequest
    {
        public required Activity Activity { get; set; }
    }
    public class Handler(AppDbContext Context, IMapper mapper) : IRequestHandler<Command>
    {

        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var activity = await Context.Activities.FindAsync([request.Activity.Id], cancellationToken) ?? throw new Exception("Cannot find activity");
            mapper.Map(request.Activity, activity);
            await Context.SaveChangesAsync(cancellationToken);
        }
    }

}