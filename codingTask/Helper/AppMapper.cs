using AutoMapper;
using codingTask.DTO;
using codingTask.Models;

namespace codingTask.Helper;

public class AppMapper : Profile
{
    public AppMapper()
    {
        CreateMap<TruckDTO, Truck>();
        CreateMap<Truck, TruckDTO>();
    }
}
