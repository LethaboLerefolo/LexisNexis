using AutoMapper;
using CMM.Data.Entities;
using CMM.Domain.Models.Requests;
using CMM.Domain.Models.Responses;

namespace CMM.Domain.Utils
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ContentItem, ContentItemResponse>();

            CreateMap<UpdateContentItemRequest, ContentItem>()
            .ForAllMembers(opts => opts.Condition(
                (src, dest, srcMember) => srcMember != null
            ));
        }
    }
}
