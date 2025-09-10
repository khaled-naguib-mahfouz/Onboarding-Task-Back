namespace Onboarding_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServices _userServices;

        public UserController(IUserServices userServices)
        {
            _userServices = userServices;
        }
        [HttpPost("createUser")]
        public async Task<ActionResult> CreateUser([FromBody]User user)
        {
                return Ok(await _userServices.CreateUser(user));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetUser(string id)
        {
            return Ok(await _userServices.GetUserById(id));
        }

        [HttpPut("updateUser")]
        public async Task<ActionResult> UpdateUser([FromQuery] string id, [FromBody] User UpdatedUser)
        {
            var ExistingUser = await _userServices.GetUserById(id);
            var result =await _userServices.UpdateUser(ExistingUser, UpdatedUser);
            return Ok(result);
        }
    }
}
