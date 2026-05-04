using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GerenciarLivrosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class GerenciarLivrosBaseController : ControllerBase
    {
    }
}
