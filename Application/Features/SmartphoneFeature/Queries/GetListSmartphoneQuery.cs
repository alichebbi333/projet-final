using Application.Interfaces;
using Application.Setting;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.SmartphoneFeature.Queries
{
    public class GetListSmartphoneQuery : IRequest<ResponseHttp>
    {
        public class GetListTestQueryHandler : IRequestHandler<GetListSmartphoneQuery, ResponseHttp>
        {
            private readonly IDematContext _dematContext;
            public GetListTestQueryHandler(IDematContext dematContext)
            {
                _dematContext = dematContext;
            }

            public async Task<ResponseHttp> Handle(GetListSmartphoneQuery request, CancellationToken cancellationToken)
            {
                var tests = await _dematContext.Tests.Where(x => x.IsDeleted == false).ToListAsync(cancellationToken);
                return new ResponseHttp
                {
                    Status = 200,
                    Fail_Messages = "None",
                    Resultat = new
                    {
                        Tests = tests
                    }
                };
            }
        }
    }

}
