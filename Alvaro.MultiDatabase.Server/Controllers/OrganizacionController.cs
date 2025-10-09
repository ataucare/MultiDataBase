using Alvaro.MultiDatabase.Core.Entities;
using Alvaro.MultiDatabase.Core.Interfaces;
using Alvaro.MultiDatabase.Server.DTOs;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Alvaro.MultiDatabase.Server.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrganizacionController : ControllerBase
    {
        private readonly TypeAdapterConfig _typeAdapterConfig;
        private readonly IOrganizacionService _organizacionService;
        public OrganizacionController(IOrganizacionService organizacionService)
        {
            _typeAdapterConfig = GetTypeAdapterConfig();
            _organizacionService = organizacionService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var organizaciones = await _organizacionService.GetAllOrganizacionesAsync();
            var organizacionesDto = organizaciones.Adapt<List<OrganizacionDto>>(_typeAdapterConfig);
            return Ok(organizaciones);
        }

        #region Mapper side
        private static TypeAdapterConfig GetTypeAdapterConfig()
        {
            var config = new TypeAdapterConfig();

            config.NewConfig<Organizacion, OrganizacionDto>();

            return config;
        }
        #endregion
    }
}
