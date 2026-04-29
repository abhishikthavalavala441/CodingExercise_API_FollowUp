using AutoMapper;
using APITest.Features.Employees.CreateEmployee;
using APITest.Features.Employees.UpdateEmployee;
using APITest.Models;

namespace APITest.Features.Employees.Mappings;

// AutoMapper profile that defines how DTOs convert to the Employee model.
// AutoMapper discovers this profile automatically when registered in Program.cs.
public class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        // CreateEmployeeDto → Employee: Id is ignored here — the data service assigns it
        CreateMap<CreateEmployeeDto, Employee>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // UpdateEmployeeDto → Employee: Id is ignored — it comes from the route, not the body
        CreateMap<UpdateEmployeeDto, Employee>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
