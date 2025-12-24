using AutoMapper;

namespace WebApplication1.Mappings
{
    public static class AutoMapperConfig
    {
        private static IMapper _mapper;

        public static IMapper GetMapper()
        {
            if (_mapper == null)
            {
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile<MappingProfile>();
                });
                _mapper = config.CreateMapper();
            }
            return _mapper;
        }
    }
}