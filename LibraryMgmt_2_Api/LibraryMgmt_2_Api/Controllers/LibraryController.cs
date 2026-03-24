using LibraryMgmt_2_Api.Dtos;
using LibraryMgmt_2_Api.Repositories;
using Microsoft.AspNetCore.Http;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMgmt_2_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly ILibraryRepository _repository;

        public LibraryController(ILibraryRepository repository)
        {
            _repository = repository;
        }
        //[HttpGet("all")]
        //public async Task<ActionResult<IEnumerable<LibraryDto>>> GetAllLibraries()
        //{
        //    try
        //    {
        //        var libraries = await _repository.GetAllLibraries();

        //        if (libraries == null || !libraries.Any())
        //        {
        //            return Ok(new
        //            {
        //                Success = true,
        //                Message = "No libraries found",
        //                Code = 200,
        //                Libraries = new List<LibraryDto>()
        //            });
        //        }

        //        return Ok(new
        //        {
        //            Success = true,
        //            Message = "Libraries retrieved successfully",
        //            Code = 200,
        //            Libraries = libraries
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            Success = false,
        //            Message = $"Error: {ex.Message}",
        //            Code = 500
        //        });
        //    }
        //}


        // GET: api/Library/all
        [HttpGet("GetAllLibraries")]
        public async Task<ActionResult<IEnumerable<LibraryDto>>> GetAllLibraries()
        {
            try
            {
                var libraries = await _repository.GetAllLibraries();
                return Ok(new
                {
                    Success = true,
                    Message = "Libraries retrieved successfully",
                    Code = 200,
                    Libraries = libraries
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    Code = 500
                });
            }
        }

        // GET: api/Library/5
        [HttpGet("GetLibraryById/{id}")]
        public async Task<ActionResult<LibraryDto>> GetLibrary(int id)
        {
            try
            {
                var library = await _repository.GetLibraryById(id);
                if (library == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Library not found",
                        Code = 404
                    });
                }
                return Ok(new
                {
                    Success = true,
                    Message = "Library retrieved successfully",
                    Code = 200,
                    Library = library
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    Code = 500
                });
            }
        }

        // POST: api/Library
        [HttpPost("CreateLibrary")]
        public async Task<ActionResult<LibraryDto>> CreateLibrary([FromBody] string libraryName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(libraryName))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Library name cannot be empty",
                        Code = 400
                    });
                }

                var createdLibrary = await _repository.CreateLibrary(libraryName.Trim());

                return CreatedAtAction(
                    nameof(GetLibrary),
                    new { id = createdLibrary.LibraryID },
                    new
                    {
                        Success = true,
                        Message = "Library created successfully",
                        Code = 201,
                        Library = createdLibrary
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Failed to create library",
                    Error = ex.Message,
                    Code = 500
                });
            }
        }

        // PUT: api/Library/5
        [HttpPut("UpdateLibraryById/{id}")]

        public async Task<IActionResult> UpdateLibrary(int id, LibraryDto libraryDto)
        {
            try
            {
                // Validate ID mismatch
                if (id != libraryDto.LibraryID)
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Message = "Library ID mismatch",
                        Code = 400
                    });
                }

                // Update the library
                var success = await _repository.UpdateLibrary(id, libraryDto);
                if (!success)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Library not found",
                        Code = 404
                    });
                }

               
                return Ok(new
                {
                    Message = "Updated successfully",
                    Success = true,
                    Code=200
                });
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error updating library: {ex.Message}",
                    Code = 500
                });
            }
        }

        // DELETE: api/Library/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibrary(int id)
        {
            try
            {
                var success = await _repository.DeleteLibrary(id);
                if (!success)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "Library not found",
                        Code = 404
                    });
                }

                return Ok(new
                {
                    Message = "Deleted successfully",
                    Success = true,
                    Code = 200
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error deleting library: {ex.Message}",
                    Code = 500
                });
            }
        }
    }
}
