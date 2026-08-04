
using Domain;
using Microsoft.AspNetCore.Mvc;
using Application.Activities.Queries;
using Application.Activities.Commands;
using Application.Activities.DTOs;
using Application.Core;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers;

public class ActivitiesController : BaseApiController
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await Mediator.Send(new GetActivityList.Query());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivityDetail(string id)
    {
        Result<Activity> result = await Mediator.Send(new GetActivityDetails.Query { Id = id });
        if (!result.IsSuccess && result.Code == 404)
        {
            return NotFound();
        }
        if (result.IsSuccess && result.Value != null)
        {
            return result.Value;
        }
        return BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(CreateActivityDto activityDto)
    {
        var command = new CreateActivity.Command { ActivityDto = activityDto };
        return await Mediator.Send(command);
    }

    [HttpPut]
    public async Task<ActionResult> EditActivity(EditActivityDto activityDto)
    {
        await Mediator.Send(new EditActivity.Command { ActivityDto = activityDto });
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteActivity(string id)
    { 
        await Mediator.Send(new DeleteActivity.Command { Id = id });
        return Ok();
    }
} 