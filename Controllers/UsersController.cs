using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new List<User>();
        private static int nextId = 1;

        // GET: api/users
        [HttpGet]
        public ActionResult<List<User>> GetAll()
        {
            return Ok(users);
        }

        // GET: api/users/1
        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound(new { error = "User not found" });

            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> Create(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                return BadRequest(new { error = "Name and Email are required" });
            }

            user.Id = nextId++;
            users.Add(user);

            return Ok(user);
        }

        // PUT: api/users/1
        [HttpPut("{id}")]
        public ActionResult Update(int id, User updatedUser)
        {
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound(new { error = "User not found" });

            if (string.IsNullOrWhiteSpace(updatedUser.Name) || string.IsNullOrWhiteSpace(updatedUser.Email))
            {
                return BadRequest(new { error = "Invalid data" });
            }

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;

            return Ok(user);
        }

        // DELETE: api/users/1
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                return NotFound(new { error = "User not found" });

            users.Remove(user);
            return Ok(new { message = "User deleted" });
        }
    }
}