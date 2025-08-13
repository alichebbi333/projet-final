using Application.Features.SmartphoneFeature.Dtos;
using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.SmartphoneFeature.Commands
{
    public record AddSmartphoneCommand(
        string Brand,
        string Model,
        int Price,
        string StorageGb,
        string OperatingSystem,
        string Ram,
        string Battery,
        string Connectivity,
        string imageUrl

        ) : IRequest<ResponseHttp>
    {
        public class AddSmartphoneCommandNewHandler : IRequestHandler<AddSmartphoneCommand, ResponseHttp>
        {
            private readonly ISmartphoneRepository smartphoneRepository;
            private readonly IMapper mapper;
            

            public AddSmartphoneCommandNewHandler(ISmartphoneRepository smartphoneRepository, IMapper mapper)
            {
                this.smartphoneRepository = smartphoneRepository;
                this.mapper = mapper;
            }

            public async Task<ResponseHttp> Handle(AddSmartphoneCommand request, CancellationToken cancellationToken)
            {
                try
                {
                    var Smartphone = this.mapper.Map<Smartphone>(request);

                    Smartphone = await this.smartphoneRepository.Post(Smartphone);
                    await this.smartphoneRepository.SaveChange(cancellationToken);

                    return new ResponseHttp()
                    {
                        Resultat = this.mapper.Map<SmartphoneDTO>(Smartphone),
                        Status = 200
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseHttp
                    {
                        Fail_Messages = ex.Message,
                        Status = StatusCodes.Status400BadRequest,
                    };
                }
            }
        }
    }
}
