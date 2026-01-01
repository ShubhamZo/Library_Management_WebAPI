using LibraryApp.Business;
using LibraryApp.Business.MembersBusiness;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        public IMemberServices _memberServices;
        public MembersController(IMemberServices memberServices)
        { 
            _memberServices = memberServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllMembers()
            => Ok(await _memberServices.GetMembersAsync());
    }
}
