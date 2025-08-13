using Application.Features.SmartphoneFeature.Dtos;

using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.SmartphoneFeature.Queries
{
    public record GetSmartphoneByIdNewQuery(
        Guid SmartphoneId) : IRequest<ResponseHttp>
    {
        public class GetSmartphoneByIdNewQueryHandler : IRequestHandler<GetSmartphoneByIdNewQuery, ResponseHttp>
        {
            private readonly ISmartphoneRepository smartphoneRepository;
            private readonly IMapper mapper;

            public GetSmartphoneByIdNewQueryHandler(ISmartphoneRepository smartphoneRepository, IMapper mapper)
            {
                this.smartphoneRepository = smartphoneRepository;
                this.mapper = mapper;
            }

            public async Task<ResponseHttp> Handle(GetSmartphoneByIdNewQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    var smartphone = await smartphoneRepository.GetByIdAsync(request.SmartphoneId, cancellationToken);

                    if (smartphone == null)
                        return new ResponseHttp()
                        {
                            Status = 404,
                            Fail_Messages = "Smartphone not found !"
                        };

                    return new ResponseHttp()
                    {

                        Resultat = this.mapper.Map<SmartphoneDTO>(smartphone),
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
