using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shift_System.Application.Features.Documents.Commands;
using Shift_System.Shared.Helpers;
using System.Security.Claims;

namespace Shift_System.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public FileUploadController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Create")]
        public async Task<ActionResult<Result<Guid>>> Create([FromForm] CreateDocumentCommand command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (command.Files == null || !command.Files.Any())
            {
                return BadRequest(Messages.File_Not_Found_TR);
            }
            command.CreatedBy = Guid.Parse(userId);
            command.TableName = "Deneme";
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result<Guid>>> Delete(Guid id)
        {
            return await _mediator.Send(new DeleteDocumentsCommand(id));
        }

    }
}