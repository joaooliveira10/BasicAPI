using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFristApi.Communication.Requests;
using MyFristApi.Communication.Responses;

namespace MyFristApi.Controllers
{
    public class UserController : MyFirstApiBaseController
    {
        [HttpGet]
        // [Route("{id}/person/{nickname}")]
        [Route("{id}")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string),StatusCodes.Status404NotFound)]
        public IActionResult GetUserById([FromRoute] int id)
        {
            var response = new User
            {
                Id = 1,
                Name = "John Doe",
                Age = 30
            };
            
            return Ok(response);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisteredUser), StatusCodes.Status201Created)]
        public IActionResult CreateUser(RequestRegisterUserJson request)
        {
            var response = new ResponseRegisteredUser()
            {
                Id = 1,
                Name = request.Name,
            };
            return Created(string.Empty, response);
        }
        
        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult UpdateUserById(
            [FromRoute] int id,
            [FromBody] ResquestUpdateUserProfileJason resquest)
        {
            return NoContent();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult DeleteUser()
        {
            return NoContent();
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<User>), StatusCodes.Status200OK)]
        public IActionResult GetAllUsers()
        {
            var response = new List<User>()
            {
                new User
                {
                    Id = 1,
                    Name = "John Doe",
                    Age = 30
                },
                new User
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Age = 25
                },
                new User
                {
                    Id = 3,
                    Name = "Alice Johnson",
                    Age = 28
                }

            };
            var key = GetCustomKey();
            
            return Ok(key);
        }
        
        [HttpPut("change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult ChangeUserPassword([FromBody] RequestChangePasswordJson request)
        {
            return NoContent();
        }
        
    }
}
