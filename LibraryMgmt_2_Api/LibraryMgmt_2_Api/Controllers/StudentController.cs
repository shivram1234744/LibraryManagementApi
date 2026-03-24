using LibraryMgmt_2_Api.Dtos;
using LibraryMgmt_2_Api.Model;
using LibraryMgmt_2_Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LibraryMgmt_2_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<StudentController> _logger;

        public StudentController(IStudentRepository repository, IWebHostEnvironment environment, ILogger<StudentController> logger)
        {
            _repository = repository;
            _environment = environment;
            _logger = logger;
        }

        // ================ GET METHODS ================



        [HttpGet("all")]
        public async Task<ActionResult<GetAllStudentsResponse>> GetAllStudents(
    [FromQuery] string search = null,
    [FromQuery] string libraryIds = null,
    [FromQuery] int? status = null,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
        {
            try
            {
                // Parse library IDs from comma-separated string
                List<int> libraryIdList = null;
                if (!string.IsNullOrEmpty(libraryIds))
                {
                    libraryIdList = libraryIds.Split(',')
                        .Select(id => int.TryParse(id, out var num) ? num : (int?)null)
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                        .ToList();
                }

                // Validate pagination parameters
                if (pageNumber < 1)
                {
                    return BadRequest(new GetAllStudentsResponse
                    {
                        Success = false,
                        Message = "Page number must be greater than 0",
                        Code = 400
                    });
                }

                if (pageSize < 1)
                {
                    return BadRequest(new GetAllStudentsResponse
                    {
                        Success = false,
                        Message = "Page size must be greater than 0",
                        Code = 400
                    });
                }

                var (students, totalCount) = await _repository.GetAllStudents(
                    searchTerm: search,
                    libraryIds: libraryIdList,
                    status: status,
                    pageNumber: pageNumber,
                    pageSize: pageSize);

                return Ok(new GetAllStudentsResponse
                {
                    Success = true,
                    Message = "Students retrieved successfully",
                    Code = 200,
                    TotalCount = totalCount,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    Students = students.ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new GetAllStudentsResponse
                {
                    Success = false,
                    Message = $"Error retrieving students: {ex.Message}",
                    Code = 500
                });
            }
        }

  

        [HttpGet("GetFewDataFromStudents")]

        public async Task<IActionResult> GetAllStudents(
    [FromQuery] string searchTerm = null,
    [FromQuery] List<int>? libraryIds = null,
    [FromQuery] bool includeUnassigned = false, // Add this parameter
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
        {
            try
            {
                var (students, totalCount) = await _repository.GetAllStudentsAsync(
                    searchTerm, libraryIds, includeUnassigned, pageNumber, pageSize);

                return Ok(new
                {
                    Students = students,
                    TotalCount = totalCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching students.");
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = "An error occurred while fetching students.",
                    Status = 500,
                    Instance = HttpContext.Request.Path
                });
            }
        }
        //public async Task<ActionResult<IEnumerable<StudentViewModel>>> GetAllStudents()
        //{
        //    try
        //    {
        //        var students = await _repository.GetAllStudentsAsync();
        //        return Ok(students);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "An error occurred while fetching students.");
        //        return StatusCode(500, new ProblemDetails
        //        {
        //            Title = "Internal Server Error",
        //            Detail = "An error occurred while fetching students.",
        //            Status = 500,
        //            Instance = HttpContext.Request.Path
        //        });
        //    }
        //}
        //   [HttpGet("all")]
        //   public async Task<ActionResult<GetAllStudentsResponse>> GetAllStudents(
        //[FromQuery] string search = null,
        //[FromQuery] string libraryIds = null,
        //[FromQuery] int? status = null)
        //   {
        //       try
        //       {
        //           // Parse library IDs from comma-separated string
        //           List<int> libraryIdList = null;
        //           if (!string.IsNullOrEmpty(libraryIds))
        //           {
        //               libraryIdList = libraryIds.Split(',')
        //                   .Select(id => int.TryParse(id, out var num) ? num : (int?)null)
        //                   .Where(id => id.HasValue)
        //                   .Select(id => id.Value)
        //                   .ToList();
        //           }

        //           var (students, totalCount) = await _repository.GetAllStudents(
        //               searchTerm: search,
        //               libraryIds: libraryIdList,
        //               status: status);

        //           return Ok(new GetAllStudentsResponse
        //           {
        //               Success = true,
        //               Message = "Students retrieved successfully",
        //               Code = 200,
        //               TotalCount = totalCount,
        //               Students = students.ToList()
        //           });
        //       }
        //       catch (Exception ex)
        //       {
        //           return StatusCode(500, new GetAllStudentsResponse
        //           {
        //               Success = false,
        //               Message = $"Error retrieving students: {ex.Message}",
        //               Code = 500
        //           });
        //       }
        //   }

        //[HttpGet("paginated")]
        //public async Task<ActionResult<GetAllStudentsResponse>> GetStudentsPaginated(
        //    [FromQuery] int pageNumber = 1,
        //    [FromQuery] int pageSize = 10)
        //{
        //    try
        //    {
        //        if (pageNumber < 1) pageNumber = 1;
        //        if (pageSize < 1) pageSize = 10;
        //        if (pageSize > 100) pageSize = 100;

        //        var response = await _repository.GetAllStudentsPaginated(pageNumber, pageSize);
        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new GetAllStudentsResponse
        //        {
        //            Success = false,
        //            Message = $"Error retrieving students: {ex.Message}",
        //            Code = 500
        //        });
        //    }
        //}



        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudentById(int id)
        {
            try
            {
                var student = await _repository.GetStudentById(id);

                if (student == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Student with ID {id} not found",
                        Code = 404
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Student retrieved successfully",
                    Code = 200,
                    Student = student
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error retrieving student: {ex.Message}",
                    Code = 500
                });
            }
        }

        //[HttpGet("bystudentid/{studentId}")]
        //public async Task<ActionResult<StudentDto>> GetStudentByStudentId(int studentId)
        //{
        //    try
        //    {
        //        var student = await _repository.GetStudentByStudentId(studentId);

        //        if (student == null)
        //        {
        //            return NotFound(new
        //            {
        //                Success = false,
        //                Message = $"Student with StudentID {studentId} not found",
        //                Code = 404
        //            });
        //        }

        //        return Ok(new
        //        {
        //            Success = true,
        //            Message = "Student retrieved successfully",
        //            Code = 200,
        //            Student = student
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            Success = false,
        //            Message = $"Error retrieving student: {ex.Message}",
        //            Code = 500
        //        });
        //    }
        //}

        // ================ CREATE METHOD ================

        [HttpPost("create")]
        public async Task<ActionResult<CreateStudentResponse>> CreateStudent([FromForm] CreateStudentRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.StudentName))
                {
                    return BadRequest(new CreateStudentResponse
                    {
                        Success = false,
                        Message = "Student Name is required",
                        Code = 400
                    });
                }

                // ✅ Library ID database se aayegi - yahan fix karo
                // Aapko frontend se LibraryID bhejna hoga ya phir koi default logic lagaani hogi

                // Option 1: Frontend se LibraryID aayega (recommended)
                if (!request.LibraryID.HasValue)
                {
                    return BadRequest(new CreateStudentResponse
                    {
                        Success = false,
                        Message = "Library ID is required",
                        Code = 400
                    });
                }

                // ✅ StudentID auto-generate based on LibraryID
                request.StudentID = await _repository.GetNextStudentIdForLibrary(request.LibraryID);

                // Rest of your file upload code...
                string rootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                string photoFolder = Path.Combine(rootPath, "images", "photograph");
                string aadharFrontFolder = Path.Combine(rootPath, "images", "aadharfront");
                string aadharBackFolder = Path.Combine(rootPath, "images", "aadharback");

                Directory.CreateDirectory(photoFolder);
                Directory.CreateDirectory(aadharFrontFolder);
                Directory.CreateDirectory(aadharBackFolder);

                // Process Photograph
                if (request.PhotographFile != null && request.PhotographFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(request.PhotographFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return BadRequest(new CreateStudentResponse
                        {
                            Success = false,
                            Message = "Invalid photograph file format. Only JPG, JPEG, PNG, and GIF are allowed.",
                            Code = 400
                        });
                    }

                    string fileName = $"{Guid.NewGuid()}{fileExtension}";
                    string fullPath = Path.Combine(photoFolder, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await request.PhotographFile.CopyToAsync(stream);
                    }

                    request.PhotographUrl = fileName;
                }

                // Process Aadhar Front
                if (request.AadharFrontFile != null && request.AadharFrontFile.Length > 0)
                {
                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.AadharFrontFile.FileName)}";
                    string fullPath = Path.Combine(aadharFrontFolder, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await request.AadharFrontFile.CopyToAsync(stream);
                    }

                    request.AadharFrontUrl = fileName;
                }

                // Process Aadhar Back
                if (request.AadharBackFile != null && request.AadharBackFile.Length > 0)
                {
                    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.AadharBackFile.FileName)}";
                    string fullPath = Path.Combine(aadharBackFolder, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await request.AadharBackFile.CopyToAsync(stream);
                    }

                    request.AadharBackUrl = fileName;
                }

                // ✅ ADD THIS HERE (IMPORTANT)
                string tid = await _repository.GenerateTId(request.LibraryID.Value);
                request.Tid = tid;


                var response = await _repository.CreateStudent(request);

                if (response.Success)
                {
                    return Ok(new CreateStudentResponse
                    {
                        Success = true,
                        Message = "Student registered successfully",
                        Code = 200,
                        StudentId = request.StudentID,
                        StudentName = request.StudentName,
                        PhotographUrl = request.PhotographUrl,
                        AadharFrontUrl = request.AadharFrontUrl,
                        AadharBackUrl = request.AadharBackUrl
                    });
                }
                else
                {
                    return StatusCode(response.Code, response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new CreateStudentResponse
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}",
                    Code = 500
                });
            }
        }
        // ================ UPDATE METHOD ================
        [HttpPut("update/{id}")]
        public async Task<ActionResult<UpdateStudentResponse>> UpdateStudent(int id, [FromForm] UpdateStudentRequest request)
        {
            try
            {
                string rootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                string photoFolder = Path.Combine(rootPath, "images", "photograph");
                string aadharFrontFolder = Path.Combine(rootPath, "images", "aadharfront");
                string aadharBackFolder = Path.Combine(rootPath, "images", "aadharback");

                // ✅ Get existing student (for old file delete)
                var existingStudent = await _repository.GetStudentById(id);  // Make sure this method exists
                if (existingStudent == null)
                {
                    return NotFound(new UpdateStudentResponse
                    {
                        Success = false,
                        Message = $"Student with ID {id} not found",
                        Code = 404
                    });
                }

                // ================= 📸 Photograph =================
                if (request.PhotographFile != null && request.PhotographFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var ext = Path.GetExtension(request.PhotographFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(ext))
                    {
                        return BadRequest(new UpdateStudentResponse
                        {
                            Success = false,
                            Message = "Only JPG, JPEG, PNG, GIF allowed",
                            Code = 400
                        });
                    }

                    // ✅ delete old file
                    if (!string.IsNullOrEmpty(existingStudent.PhotographUrl))
                    {
                        var oldPath = Path.Combine(photoFolder, existingStudent.PhotographUrl);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    var fileName = $"{Guid.NewGuid()}{ext}";
                    var fullPath = Path.Combine(photoFolder, fileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await request.PhotographFile.CopyToAsync(stream);

                    request.PhotographUrl = fileName;
                }

                // ================= 🪪 Aadhar Front =================
                if (request.AadharFrontFile != null && request.AadharFrontFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existingStudent.AadharFrontUrl))
                    {
                        var oldPath = Path.Combine(aadharFrontFolder, existingStudent.AadharFrontUrl);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.AadharFrontFile.FileName)}";
                    var fullPath = Path.Combine(aadharFrontFolder, fileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await request.AadharFrontFile.CopyToAsync(stream);

                    request.AadharFrontUrl = fileName;
                }

                // ================= 🪪 Aadhar Back =================
                if (request.AadharBackFile != null && request.AadharBackFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(existingStudent.AadharBackUrl))
                    {
                        var oldPath = Path.Combine(aadharBackFolder, existingStudent.AadharBackUrl);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(request.AadharBackFile.FileName)}";
                    var fullPath = Path.Combine(aadharBackFolder, fileName);

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await request.AadharBackFile.CopyToAsync(stream);

                    request.AadharBackUrl = fileName;
                }

                // ✅ IMPORTANT: Call repository with both id and request
                var response = await _repository.UpdateStudent(id, request);  // Make sure your repository accepts (int id, UpdateStudentRequest request)

                if (response.Success)
                    return Ok(response);

                if (response.Code == 404)
                    return NotFound(response);

                return StatusCode(response.Code, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new UpdateStudentResponse
                {
                    Success = false,
                    Message = ex.Message,
                    Code = 500
                });
            }
        }

        // ================ DELETE METHODS ================

        [HttpDelete("harddelete/{id}")]
        public async Task<ActionResult<DeleteStudentResponse>> HardDeleteStudent(int id)
        {
            try
            {
                // First get student details to delete files
                var student = await _repository.GetStudentById(id);

                if (student == null)
                {
                    return NotFound(new DeleteStudentResponse
                    {
                        Success = false,
                        Message = $"Student with ID {id} not found",
                        Code = 404
                    });
                }

                // Delete associated files
                string rootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

                // Delete photograph
                if (!string.IsNullOrEmpty(student.PhotographUrl))
                {
                    string photoPath = Path.Combine(rootPath, "images", "photograph", student.PhotographUrl);
                    if (System.IO.File.Exists(photoPath))
                    {
                        System.IO.File.Delete(photoPath);
                    }
                }

                // Delete aadhar front
                if (!string.IsNullOrEmpty(student.AadharFrontUrl))
                {
                    string frontPath = Path.Combine(rootPath, "images", "aadharfront", student.AadharFrontUrl);
                    if (System.IO.File.Exists(frontPath))
                    {
                        System.IO.File.Delete(frontPath);
                    }
                }

                // Delete aadhar back
                if (!string.IsNullOrEmpty(student.AadharBackUrl))
                {
                    string backPath = Path.Combine(rootPath, "images", "aadharback", student.AadharBackUrl);
                    if (System.IO.File.Exists(backPath))
                    {
                        System.IO.File.Delete(backPath);
                    }
                }

                var response = await _repository.DeleteStudent(id);

                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return StatusCode(response.Code, response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new DeleteStudentResponse
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}",
                    Code = 500
                });
            }
        }

        [HttpDelete("softdelete/{id}")]
        public async Task<ActionResult<DeleteStudentResponse>> SoftDeleteStudent(int id)
        {
            try
            {
                var response = await _repository.SoftDeleteStudent(id);

                if (response.Success)
                {
                    return Ok(response);
                }
                else if (response.Code == 404)
                {
                    return NotFound(response);
                }
                else
                {
                    return StatusCode(response.Code, response);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new DeleteStudentResponse
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}",
                    Code = 500
                });
            }
        }


        [HttpGet("GetByTid/{Tid}")]

        //public async Task<StudentDto> GetByTid(string Tid)
        //{
        //    try
        //    {
        //        var response = await _repository.GetByTid(Tid);
        //        if (response == null)
        //        {
        //            return NotFound(
        //                new {
        //                    Success = false,
        //                    Message = $"Student not found by this Tid={Tid}",


        //                    Code = 404
        //                });
        //        }


        //        return Ok(new
        //        {
        //            Success = true,
        //            Message = "Student retrieved successfully",
        //            Code = 200,
        //            Student = response
        //        });




        //    }
        //    catch
        //    {
        //        return StatusCode(404, new
        //        {

        //            Message = $"An Error Occured when want to retrieve strudent by Tid={Tid}"
        //        });
        //    }
        //}

        public async Task<ActionResult<StudentDto>> GetByTid(string Tid)
        {
            try
            {
                var response = await _repository.GetByTid(Tid);
                if (response == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Student not found by this Tid={Tid}",
                        Code = 404
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Student retrieved successfully",
                    Code = 200,
                    Student = response
                });
            }
            catch (Exception ex)
            {
                return StatusCode(404, new
                {
                    Success = false,
                    Message = $"An Error Occurred while retrieving student by Tid={Tid}",
                    Error = ex.Message
                });
            }
        }


        [HttpPost("addpayment")]
        public async Task<IActionResult> AddPayment([FromBody] AddPaymentDto payment)
        {
            try
            {
                // Validate model
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Add payment
                var result = await _repository.AddPayment(payment);

                // Return success response
                return Ok(new
                {
                    success = true,
                    message = "Payment added successfully!",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }


        [HttpGet("receipt/{receiptNumber}")]
        public async Task<IActionResult> GetPaymentByReceiptNumber(string receiptNumber)
        {
            try
            {
                var payment = await _repository.GetPaymentByReceiptNumber(receiptNumber);
                if (payment == null)
                    return NotFound(new { success = false, message = "Payment not found" });

                return Ok(new { success = true, data = payment });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



        [HttpDelete("PaymentSoftdelete/{receiptNumber}")]
        public async Task<IActionResult> SoftDeletePayment(int receiptNumber, int studentAutoId)
        {
            try
            {
                var result = await _repository.SoftDeletePayment(receiptNumber);

                if (result)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Payment deleted successfully (soft delete)"
                    });
                }
                else
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Payment not found or already deleted"
                    });
                }
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }



    }
}
