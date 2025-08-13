using Application.Features.SmartphoneFeature.Dtos;
using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.SmartphoneFeature.Commands
{
    public record DeleteSmartphoneCommand(
        Guid SmartphoneId
        ) : IRequest<ResponseHttp>
    {
        

        public  class DeleteSmartphoneCommandNewHandler : IRequestHandler<DeleteSmartphoneCommand, ResponseHttp>
        {
            private readonly ISmartphoneRepository smartphoneRepository;
            private readonly IMapper mapper;

            public DeleteSmartphoneCommandNewHandler(ISmartphoneRepository smartphoneRepository, IMapper mapper)
            {
                this.smartphoneRepository = smartphoneRepository;
                this.mapper = mapper;

            }

            public async Task<ResponseHttp> Handle(DeleteSmartphoneCommand request, CancellationToken cancellationToken)
            {
                var smartphone = await this.smartphoneRepository.GetById(request.SmartphoneId);

                if (smartphone == null)
                {
                    return new ResponseHttp
                    {
                        Fail_Messages = "No test found",
                        Status = StatusCodes.Status400BadRequest,
                    };
                }

                await this.smartphoneRepository.SoftDelete(request.SmartphoneId);
                await this.smartphoneRepository.SaveChange(cancellationToken);

                return new ResponseHttp
                {
                    Status = StatusCodes.Status200OK,
                };
            }

            
        }
    }
}
