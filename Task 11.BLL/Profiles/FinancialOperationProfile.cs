using AutoMapper;
using Task_11.BLL.Entities;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Profiles
{
    public class FinancialOperationProfile : Profile
    {
        public FinancialOperationProfile() 
        {
            CreateMap<FinancialOperation, FinancialOperationDTO>()
                    .ForMember(x => x.OperationId, x => x.MapFrom(y => y.Id))
                    .ReverseMap()
                    .ForMember(x => x.TransactionsType, x => x.Ignore());
        }
    }
}
