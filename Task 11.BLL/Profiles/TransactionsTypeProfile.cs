using AutoMapper;
using Task_11.BLL.Entities;
using Task_11.BLL.Models.DTO;

namespace Task_11.BLL.Profiles
{
    public class TransactionsTypeProfile : Profile
    {
        public TransactionsTypeProfile() 
        {
            CreateMap<TransactionsType, TransactionsTypeDTO>()
                .ForMember(x => x.TypeId, x => x.MapFrom(y => y.Id))
                .ReverseMap();
        }
    }
}
