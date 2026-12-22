using AutoMapper;

namespace Carglass.TechnicalAssessment.Backend.Tests._Helpers;

internal static class TestMapper
{
    public static MapperConfiguration Configuration { get; } =
        new(cfg => cfg.AddMaps(typeof(BL.Module).Assembly));

    public static IMapper Create() => Configuration.CreateMapper();
}
