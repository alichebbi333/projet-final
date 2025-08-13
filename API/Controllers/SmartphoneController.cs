
using Application.Features.SmartphoneFeature.Commands;
using Application.Features.SmartphoneFeature.Queries;
using Application.Features.SmartphoneFeature.Validators;

using Application.Setting;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/smartphone")]
    [ApiController]
    public class SmartphoneController : ControllerBase
    {
        private readonly IMediator mediator;

        public SmartphoneController(IMediator mediator)
        {
            this.mediator = mediator;
        }
        [HttpPost]
        public async Task<ActionResult> Add(AddSmartphoneCommand cmd)
        {
            try
            {
                ResponseHttp AddCustomerResult;
                AddSmartphoneCommandValidator validator = new();

                AddCustomerResult = validator.Validate(new ValidationContext<AddSmartphoneCommand>(cmd));

                if (AddCustomerResult.Status == StatusCodes.Status400BadRequest)
                {
                    return BadRequest(AddCustomerResult);
                }

                AddCustomerResult = await this.mediator.Send(cmd);

                return Ok(AddCustomerResult);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("")]
        public async Task<ActionResult> Update([FromBody] UpdateSmartphoneCommand cmd)
        {
            try
            {
                ResponseHttp updateCustomerResult;
                UpdateSmartphoneCommandValidator validator = new();

                updateCustomerResult = validator.Validate(new ValidationContext<UpdateSmartphoneCommand>(cmd));

                if (updateCustomerResult.Status == StatusCodes.Status400BadRequest)
                {
                    return BadRequest(updateCustomerResult);
                }

                updateCustomerResult = await this.mediator.Send(cmd);

                return Ok(updateCustomerResult);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(Guid id)
        {
            var result = await this.mediator.Send(new DeleteSmartphoneCommand(id));
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> Get(Guid id)
        {
            GetSmartphoneByIdNewQuery qr = new(id);
            var result = await this.mediator.Send(qr);

            return Ok(result);
        }
        [HttpGet("")]
        public async Task<ActionResult> Get(int? pageNumber, int? pageSize)
        {
            var result = await this.mediator.Send(new GetAllSmartphoneNewQuery(pageNumber, pageSize));

            return Ok(result);
        }
    }
}
