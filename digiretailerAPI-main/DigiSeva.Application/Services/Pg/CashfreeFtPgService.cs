using DigiSeva.Api.Infrastructure.Clients.HttpFactory;
using DigiSeva.Application.Interface.Pg;
using DigiSeva.Application.IRepository.User;
using DigiSeva.Domain.Config;
using DigiSeva.Domain.Models.Pg.Cashfree;
using DigiSeva.Domain.Models.Pg.Internal;
using DigiSeva.Domain.Models.Pg.Internal.Fasttag;
using DigiSeva.Domain.Models.User;
using DigiSeva.Infrastructure.Clients.HttpClientProvider.Pg.Internal;
using DigiSeva.Shared.Lib;

namespace DigiSeva.Application.Services.Pg
{
    public class CashfreeFtPgService : ICashfreeFtPgService
    {
        private readonly IHttpService _httpService;
        private readonly FasttagClientConfig _digiSevaClientConfig;
        private readonly IUserRepo _userRepo;
        private readonly AppConfig _appConfig;

        public CashfreeFtPgService(IHttpServiceFactory<FasttagHttpClientProvider> httpServiceFactory,
           FasttagClientConfig digiSevaClientConfig,
           IUserRepo userRepo,
           AppConfig appConfig)
        {
            _httpService = httpServiceFactory.GetHttpService();
            _digiSevaClientConfig = digiSevaClientConfig;
            _userRepo = userRepo;
            _appConfig = appConfig;
        }
        public async Task<ApiClientResponse> InitiatePayment(CashfreeInitiatePaymentRequest request)
        {
            if (!Globals.CheckInt(request.Amount.ToString()))
            {
                throw new Exception("Invalid transaction amount");
            }

            if (request.FirstName.Length < 1)
            {
                throw new Exception("Invalid name");
            }
            var userList = new UserListModel()
            {
                UserId = request.PartnerId,
                Status = "A",
                UserType = -1
            };
            IEnumerable<UserListResponseModel> userListResponseModel = await _userRepo.UserList(userList);
            if (userListResponseModel.Count() == 0)
            {
                throw new Exception("Invalid User login. Please re-login");
            }

            var payload = new ApiClientRequest
            {
                Amount = request.Amount,
                Email = request.Email,
                Mobile = request.Mobile,
                Name = request.FirstName,
                PartnerId = request.PartnerId,
                UserCode = request.UserBy,
                RedirectUri = _digiSevaClientConfig.CashfreeFtPg.RedirectUrl
            };

            var result = await _httpService.PostAsync<ApiClientRequest, ApiClientResponse>(_digiSevaClientConfig.CashfreeFtPg.PaymentEndpoint, payload);

            return result;
        }
    }
}
