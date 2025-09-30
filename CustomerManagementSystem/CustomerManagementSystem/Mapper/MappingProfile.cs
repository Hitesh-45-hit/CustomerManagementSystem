using AutoMapper;
using ServiceManagement.Core.Model;
using ServiceManagement.DataModel.Tables;


namespace PointsSystem.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile() 
        {
            CreateMap<CustomerDTO, Customer>();
        }

    }
}
