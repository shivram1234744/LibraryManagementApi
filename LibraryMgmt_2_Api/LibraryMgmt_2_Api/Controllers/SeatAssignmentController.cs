using LibraryMgmt_2_Api.Dtos;
using LibraryMgmt_2_Api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace LibraryMgmt_2_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatAssignmentController : ControllerBase
    {
        private readonly ISeatAssignmentService _seatService;

        public SeatAssignmentController(ISeatAssignmentService seatService)
        {
            _seatService = seatService;
        }

        /// <summary>
        /// Get students for seat assignment with optional filters
        /// </summary>
        [HttpGet("students")]
        public async Task<IActionResult> GetStudentsForSeatAssignment(
               [FromQuery] string searchTerm = null,
               [FromQuery] int? libraryId = null,
               [FromQuery] string seatStatus = null,
               [FromQuery] bool includeInactive = false)
        {
            try
            {
                // Create filter object
                var filter = new SeatAssignmentFilterDto
                {
                    SearchTerm = searchTerm,
                    LibraryID = libraryId,
                    SeatStatus = seatStatus,
                    IncludeInactive = includeInactive
                };

                var response = await _seatService.GetStudentsForSeatAssignment(filter);

                return Ok(new
                {
                    success = true,
                    message = "Students retrieved successfully",
                    data = response.Students,
                    total = response.TotalCount,
                    filteredCount = response.Students.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        /// <summary>
        /// Get a specific student by TID
        /// </summary>
        [HttpGet("student/{tid}")]
        public async Task<IActionResult> GetStudentByTid(string tid)
        {
            try
            {
                var student = await _seatService.GetStudentByTid(tid);

                if (student == null)
                    return NotFound(new { success = false, message = "Student not found" });

                return Ok(new { success = true, data = student });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Assign a seat to a student
        /// </summary>
        [HttpPost("assign")]
        public async Task<IActionResult> AssignSeat([FromBody] AssignSeatDto assignSeat)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Validate seat number range
                if (assignSeat.SeatNumber <= 0)
                    return BadRequest(new { success = false, message = "Invalid seat number" });

                var result = await _seatService.AssignSeatToStudent(assignSeat);

                if (result)
                {
                    return Ok(new
                    {
                        success = true,
                        message = $"Seat {assignSeat.SeatNumber} assigned successfully to student {assignSeat.Tid}"
                    });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to assign seat" });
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

        /// <summary>
        /// Remove seat assignment from a student
        /// </summary>
        [HttpDelete("remove/{tid}")]
        public async Task<IActionResult> RemoveSeatAssignment(string tid)
        {
            try
            {
                var result = await _seatService.RemoveSeatAssignment(tid);

                if (result)
                {
                    return Ok(new
                    {
                        success = true,
                        message = $"Seat assignment removed successfully for student {tid}"
                    });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to remove seat assignment" });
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

        /// <summary>
        /// Get available seats for a library
        /// </summary>
        [HttpGet("available-seats/{libraryId}")]
        public async Task<IActionResult> GetAvailableSeats(int libraryId)
        {
            try
            {
                var availableSeats = await _seatService.GetAvailableSeats(libraryId);

                return Ok(new
                {
                    success = true,
                    data = availableSeats,
                    total = availableSeats.Count(),
                    available = availableSeats.Count(x => x.IsAvailable),
                    occupied = availableSeats.Count(x => !x.IsAvailable)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get seat statistics
        /// </summary>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetSeatStatistics()
        {
            try
            {
                var statistics = await _seatService.GetSeatStatistics();

                return Ok(new { success = true, data = statistics });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get students by library
        /// </summary>
        [HttpGet("by-library/{libraryId}")]
        public async Task<IActionResult> GetStudentsByLibrary(int libraryId, [FromQuery] bool onlyWithSeats = false)
        {
            try
            {
                var students = await _seatService.GetStudentsByLibrary(libraryId, onlyWithSeats);

                return Ok(new
                {
                    success = true,
                    data = students,
                    total = students.Count()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Validate seat availability
        /// </summary>
        [HttpGet("validate-seat")]
        public async Task<IActionResult> ValidateSeatAvailability([FromQuery] int libraryId, [FromQuery] int seatNumber, [FromQuery] string excludeTid = null)
        {
            try
            {
                var isAvailable = await _seatService.ValidateSeatAvailability(libraryId, seatNumber, excludeTid);

                return Ok(new
                {
                    success = true,
                    isAvailable = isAvailable,
                    message = isAvailable ? "Seat is available" : "Seat is already occupied"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Bulk assign seats to students
        /// </summary>
        [HttpPost("bulk-assign")]
        public async Task<IActionResult> BulkAssignSeats([FromBody] List<AssignSeatDto> assignments)
        {
            try
            {
                if (assignments == null || !assignments.Any())
                    return BadRequest(new { success = false, message = "No assignments provided" });

                var results = new List<object>();
                var errors = new List<object>();

                foreach (var assignment in assignments)
                {
                    try
                    {
                        var result = await _seatService.AssignSeatToStudent(assignment);
                        results.Add(new { tid = assignment.Tid, seatNumber = assignment.SeatNumber, success = result });
                    }
                    catch (Exception ex)
                    {
                        errors.Add(new { tid = assignment.Tid, seatNumber = assignment.SeatNumber, error = ex.Message });
                    }
                }

                return Ok(new
                {
                    success = true,
                    processed = assignments.Count,
                    successful = results.Count,
                    failed = errors.Count,
                    results = results,
                    errors = errors
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        // Implement endpoints for seat assignment operations here

        //[HttpGet("getp/{libraryid}")]

        //public async Task<PaymentDto> Getpayment(int? libraryid)
        //{
        //    var Response = await _seatService.GetPaymentDetails(libraryid);

        //    return null;
        //}

        [HttpGet("upcoming-due-payments")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetUpcomingDuePayments(
           [FromQuery] int? libraryId = null)
        {
            try
            {
                var payments = await _seatService.GetUpcomingDuePaymentsAsync(libraryId);

                if (!payments.Any())
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "No upcoming due payments found",
                        Code = 404
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Upcoming due payments retrieved successfully",
                    Code = 200,
                    Data = payments
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error retrieving payments: {ex.Message}",
                    Code = 500
                });
            }
        }


        [HttpGet("payment-summary")]
        public async Task<ActionResult<PaymentSummaryDto>> GetPaymentSummary(
           [FromQuery] int? libraryId = null)
        {
            try
            {
                var summary = await _seatService.GetPaymentSummaryAsync(libraryId);
                

                if (summary == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "No payment summary found",
                        Code = 404
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Payment summary retrieved successfully",
                    Code = 200,
                    Data = summary
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = $"Error retrieving payment summary: {ex.Message}",
                    Code = 500
                });
            }
        }
    }
}
