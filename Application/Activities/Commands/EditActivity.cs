
using Application.Activities.DTOs;
using AutoMapper;
using MediatR;
using Persistence;

namespace Application.Activities.Commands;

public class EditActivity

{
    public class Command : IRequest
    {
        public required EditActivityDto ActivityDto { get; set; }
        // public EditActivityDto ActivityDto { get; internal set; }
    }
    public class Handler(AppDbContext Context, IMapper mapper) : IRequestHandler<Command>
    {

        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var activity = await Context.Activities.FindAsync([request.ActivityDto.Id], cancellationToken)
                ?? throw new Exception("Cannot find activity");
            mapper.Map(request.ActivityDto, activity);
            await Context.SaveChangesAsync(cancellationToken);
        }
    }

}