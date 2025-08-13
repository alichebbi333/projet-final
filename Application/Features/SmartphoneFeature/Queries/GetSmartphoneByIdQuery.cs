using Application.Interfaces;
using Application.Setting;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.SmartphoneFeature.Queries
{
    public class GetSmartphoneByIdQuery : IRequest<ResponseHttp>
    {
        public Guid Id { get; set; }
        public GetSmartphoneByIdQuery(Guid id)
        {
            Id = id;
        }
        public class GetNavigatorByIdQueryHandler : IRequestHandler<GetSmartphoneByIdQuery, ResponseHttp>
        {
            private readonly IDematContext _trackingContext;

            public GetNavigatorByIdQueryHandler(IDematContext trackingContext)
            {
                _trackingContext = trackingContext;
            }
            public async Task<ResponseHttp> Handle(GetSmartphoneByIdQuery request, CancellationToken cancellationToken)
            {
                var navigator = await _trackingContext.Smartphones
                    .Where(x => x.Id == request.Id)
                    .SingleOrDefaultAsync(cancellationToken);
                if (navigator == null)
                    return new ResponseHttp()
                    {
                        Resultat = "Not Found",
                        Status = 404,
                        Fail_Messages = "NoT Exist a Smartphone with this Id"
                    };
                return new ResponseHttp()
                {
                    Resultat = navigator,
                    Status = 200,
                    Fail_Messages = "None"
                };
            }
        }
    }

}
