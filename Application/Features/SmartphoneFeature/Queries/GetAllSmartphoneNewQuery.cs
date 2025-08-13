using Application.Features.SmartphoneFeature.Dtos;

using Application.Interfaces;
using Application.Setting;
using AutoMapper;
using Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.SmartphoneFeature.Queries
{
    public record GetAllSmartphoneNewQuery(int? pageNumber, int? pageSize) : IRequest<ResponseHttp>
    {
        public class GetAllSmartphoneNewQueryHandler : IRequestHandler<GetAllSmartphoneNewQuery, ResponseHttp>
        {
            private readonly ISmartphoneRepository smartphoneRepository;
           
            private readonly IMapper _mapper;

            public GetAllSmartphoneNewQueryHandler(ISmartphoneRepository smartphoneRepository, IMapper mapper)
            {
                this.smartphoneRepository = smartphoneRepository;
                _mapper = mapper;
            }

            public async Task<ResponseHttp> Handle(GetAllSmartphoneNewQuery request, CancellationToken cancellationToken)
            {
                PagedList<Domain.Entities.Smartphone> smartphone = await smartphoneRepository.GetAllWithTypesAsync(request.pageNumber, request.pageSize, cancellationToken);

                if (smartphone == null)
                    return new ResponseHttp
                    {
                        Fail_Messages = "No smartphone found !",
                        Status = StatusCodes.Status400BadRequest,
                    };

                var customersToReturn = _mapper.Map<PagedList<SmartphoneDTO>>(smartphone);
                return new ResponseHttp
                {
                    Status = 200,
                    Resultat = customersToReturn
                };
            }
        }
    }
}
