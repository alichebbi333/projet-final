using Application.Features.SmartphoneFeature.Dtos;

using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.SmartphoneFeature.Commands
{
    public record UpdateSmartphoneCommand(
        Guid SmartphoneId,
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
        public class UpdateSmartphoneCommandNewHandler : IRequestHandler<UpdateSmartphoneCommand, ResponseHttp>
        {
            private readonly ISmartphoneRepository smartphoneRepository;
            private readonly IMapper mapper;

            public UpdateSmartphoneCommandNewHandler(ISmartphoneRepository smartphoneRepository, IMapper mapper)
            {
                this.smartphoneRepository = smartphoneRepository;
                this.mapper = mapper;
            }

         

            public async Task<ResponseHttp> Handle(UpdateSmartphoneCommand request, CancellationToken cancellationToken)
            {
                Smartphone? smartphone = await smartphoneRepository.GetById(request.SmartphoneId);

                if (smartphone == null)
                {
                    return new ResponseHttp
                    {
                        Resultat = this.mapper.Map<SmartphoneDTO>(smartphone),
                        Fail_Messages = "Customer with this Id not found.",
                        Status = StatusCodes.Status400BadRequest,
                    };
                }
                else
                {
                    smartphone.Id = request.SmartphoneId;
                    smartphone.Price = request.Price;
                    smartphone.Model = request.Model;
                    smartphone.Brand = request.Brand;
                    smartphone.Connectivity = request.Connectivity;
                    smartphone.Battery = request.Battery;
                    smartphone.StorageGb = request.StorageGb;
                    smartphone.imageUrl = request.imageUrl;
                    smartphone.OperatingSystem = request.OperatingSystem;
                    smartphone.Ram = request.Ram;
                    await this.smartphoneRepository.Update(smartphone);
                    await this.smartphoneRepository.SaveChange(cancellationToken);

                    var customerToReturn = this.mapper.Map<SmartphoneDTO>(smartphone);
                    return new ResponseHttp
                    {
                        Resultat = customerToReturn,
                        Status = StatusCodes.Status200OK,
                    };

                }
            }
        }

    }
}
