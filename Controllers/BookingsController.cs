using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Panjab_HCB.Data;
using Panjab_HCB.DTOs;
using Panjab_HCB.Models;

namespace Panjab_HCB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(ApplicationDbContext context, ILogger<BookingsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingDto>>> GetBookings()
    {
        _logger.LogInformation("Getting all bookings");
        var bookings = await _context.Bookings
            .Select(b => new BookingDto
            {
                Id = b.Id,
                Familyuid = b.Familyuid,
                Familymemberuid = b.Familymemberuid,
                Cscid = b.Cscid,
                Townid = b.Townid,
                Constituencynumber = b.Constituencynumber,
                Slotid = b.Slotid,
                Appointmentdate = b.Appointmentdate,
                Bookedby = b.Bookedby,
                Bookingstatus = b.Bookingstatus,
                Bookingdate = b.Bookingdate,
                AcknowledgementNumber = b.AcknowledgementNumber
            })
            .ToListAsync();
        return Ok(bookings);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDto>> GetBooking(Guid id)
    {
        _logger.LogInformation("Getting booking with ID: {Id}", id);
        var booking = await _context.Bookings.FindAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("Booking with ID {Id} not found", id);
            throw new KeyNotFoundException($"Booking with ID {id} not found");
        }

        var bookingDto = new BookingDto
        {
            Id = booking.Id,
            Familyuid = booking.Familyuid,
            Familymemberuid = booking.Familymemberuid,
            Cscid = booking.Cscid,
            Townid = booking.Townid,
            Constituencynumber = booking.Constituencynumber,
            Slotid = booking.Slotid,
            Appointmentdate = booking.Appointmentdate,
            Bookedby = booking.Bookedby,
            Bookingstatus = booking.Bookingstatus,
            Bookingdate = booking.Bookingdate,
            AcknowledgementNumber = booking.AcknowledgementNumber
        };
        return Ok(bookingDto);
    }

    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingDto createDto)
    {
        _logger.LogInformation("Creating new booking for CSC: {CscId}", createDto.Cscid);
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            Familyuid = createDto.Familyuid,
            Familymemberuid = createDto.Familymemberuid,
            Cscid = createDto.Cscid,
            Townid = createDto.Townid,
            Constituencynumber = createDto.Constituencynumber,
            Slotid = createDto.Slotid,
            Appointmentdate = createDto.Appointmentdate,
            Bookedby = createDto.Bookedby ?? Guid.Empty,
            Bookingstatus = createDto.Bookingstatus,
            Bookingdate = createDto.Bookingdate,
            AcknowledgementNumber = createDto.AcknowledgementNumber
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var bookingDto = new BookingDto
        {
            Id = booking.Id,
            Familyuid = booking.Familyuid,
            Familymemberuid = booking.Familymemberuid,
            Cscid = booking.Cscid,
            Townid = booking.Townid,
            Constituencynumber = booking.Constituencynumber,
            Slotid = booking.Slotid,
            Appointmentdate = booking.Appointmentdate,
            Bookedby = booking.Bookedby,
            Bookingstatus = booking.Bookingstatus,
            Bookingdate = booking.Bookingdate,
            AcknowledgementNumber = booking.AcknowledgementNumber
        };
        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, bookingDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(Guid id, UpdateBookingDto updateDto)
    {
        _logger.LogInformation("Updating booking with ID: {Id}", id);
        var booking = await _context.Bookings.FindAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("Booking with ID {Id} not found", id);
            throw new KeyNotFoundException($"Booking with ID {id} not found");
        }

        booking.Familyuid = updateDto.Familyuid;
        booking.Familymemberuid = updateDto.Familymemberuid;
        booking.Cscid = updateDto.Cscid;
        booking.Townid = updateDto.Townid;
        booking.Constituencynumber = updateDto.Constituencynumber;
        booking.Slotid = updateDto.Slotid;
        booking.Appointmentdate = updateDto.Appointmentdate;
        booking.Bookedby = updateDto.Bookedby ?? Guid.Empty;
        booking.Bookingstatus = updateDto.Bookingstatus;
        booking.Bookingdate = updateDto.Bookingdate;
        booking.AcknowledgementNumber = updateDto.AcknowledgementNumber;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(Guid id)
    {
        _logger.LogInformation("Deleting booking with ID: {Id}", id);
        var booking = await _context.Bookings.FindAsync(id);

        if (booking == null)
        {
            _logger.LogWarning("Booking with ID {Id} not found", id);
            throw new KeyNotFoundException($"Booking with ID {id} not found");
        }

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Create a complete family booking with family head, members, and bookings in one transaction
    /// </summary>
    [HttpPost("family-booking")]
    public async Task<ActionResult<FamilyBookingResponseDto>> CreateFamilyBooking(CreateFamilyBookingRequestDto request)
    {
        _logger.LogInformation("Creating family booking for family head: {FamilyHead}", request.Familyheadname);

        var response = new FamilyBookingResponseDto();
        var errors = new List<string>();

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            int constituionNo;
            var town = _context.Towns.FirstOrDefault(x => x.Id == request.Townid);
            if(town != null)
            {
                constituionNo = town.Constituencynumber;
                request.Constituencynumber = constituionNo;
            }
            else
            {
                response.Success = false;
                response.Message = "Invalid town selected";
                response.Errors.Add("Invalid town selected");
                return BadRequest(response);
            }
                
            // Validate request
            if (request.FamilyMembers == null || !request.FamilyMembers.Any())
            {
                response.Success = false;
                response.Message = "At least one family member is required";
                response.Errors.Add("Family members list is empty");
                return BadRequest(response);
            }

            // Validate Karyakarta name
            if (string.IsNullOrWhiteSpace(request.KaryakartaName))
            {
                response.Success = false;
                response.Message = "Karyakarta name is required";
                response.Errors.Add("Karyakarta name cannot be empty");
                return BadRequest(response);
            }

            // Check if family head is in the members list
            var familyHeadMember = request.FamilyMembers.FirstOrDefault(m => m.Isfamilyhead);
            if (familyHeadMember == null)
            {
                response.Success = false;
                response.Message = "Family head must be included in family members list";
                response.Errors.Add("No member marked as family head (Isfamilyhead = true)");
                return BadRequest(response);
            }

            // Validate appointment date is not in the past
            if (request.Appointmentdate < DateOnly.FromDateTime(DateTime.Now))
            {
                response.Success = false;
                response.Message = "Cannot book appointment in the past";
                response.Errors.Add($"Appointment date {request.Appointmentdate:dd/MM/yyyy} has already passed");
                return BadRequest(response);
            }

            // Validate slot exists
            var slotExists = await _context.Bookingslots.AnyAsync(s => s.Id == request.Slotid);
            if (!slotExists)
            {
                response.Success = false;
                response.Message = "Invalid slot ID";
                response.Errors.Add($"Slot with ID {request.Slotid} does not exist");
                return BadRequest(response);
            }

            // Handle Karyakarta - Find or Create by Email
            Karyakartum? karyakarta = null;
            
            // Search by email first if provided
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                karyakarta = await _context.Karyakarta
                    .FirstOrDefaultAsync(k => k.Email != null && k.Email.ToLower() == request.Email.ToLower());
                
                if (karyakarta != null)
                {
                    _logger.LogInformation("Karyakarta found by email: {Email}, Name: {Name}, ID: {Id}", 
                        request.Email, karyakarta.Name, karyakarta.Id);
                }
            }
            
            // If not found by email, search by name as fallback
            //if (karyakarta == null && !string.IsNullOrWhiteSpace(request.KaryakartaName))
            //{
            //    karyakarta = await _context.Karyakarta
            //        .FirstOrDefaultAsync(k => k.Name.ToLower() == request.KaryakartaName.ToLower());
                    
            //    if (karyakarta != null)
            //    {
            //        _logger.LogInformation("Karyakarta found by name: {Name}, ID: {Id}", 
            //            karyakarta.Name, karyakarta.Id);
            //    }
            //}

            bool isFirstBookingInTown = false;

            if (karyakarta == null)
            {
                // Create new Karyakarta - this is their first booking
                karyakarta = new Karyakartum
                {
                    Id = Guid.NewGuid(),
                    Name = request.KaryakartaName,
                    Assignedtownid = request.Townid.ToString(), // Assign town for first time
                    Email = request.Email,
                    Mobilenumber = request.Mobilenumber
                };
                _context.Karyakarta.Add(karyakarta);
                // Don't save yet - will be saved with the transaction
                isFirstBookingInTown = true;
                _logger.LogInformation("New Karyakarta prepared: {Name}, Email: {Email}, ID: {Id}, Assigned to Town: {TownId}", 
                    karyakarta.Name, karyakarta.Email, karyakarta.Id, request.Townid);
            }
            else
            {
                // Existing Karyakarta - check if this is first booking in this town
                if (string.IsNullOrWhiteSpace(karyakarta.Assignedtownid))
                {
                    // First booking in any town - assign this town
                    karyakarta.Assignedtownid = request.Townid.ToString();
                    _context.Karyakarta.Update(karyakarta);
                    // Don't save yet - will be saved with the transaction
                    isFirstBookingInTown = true;
                    _logger.LogInformation("Karyakarta {Name} (ID: {Id}) prepared for Town assignment: {TownId} (first booking)", 
                        karyakarta.Name, karyakarta.Id, request.Townid);
                }
                else
                {
                    _logger.LogInformation("Karyakarta {Name} (ID: {Id}) already assigned to Town: {TownId}", 
                        karyakarta.Name, karyakarta.Id, karyakarta.Assignedtownid);
                }
            }

            // Validate family members list
            if (request.FamilyMembers == null || !request.FamilyMembers.Any())
            {
                return BadRequest(new { 
                    success = false, 
                    message = "At least one family member is required for booking" 
                });
            }

            // Get district_id based on constituency number
            var constituency = await _context.Constituencies
                .FirstOrDefaultAsync(c => c.Number == request.Constituencynumber);

            if (constituency == null)
            {
                return BadRequest(new { 
                    success = false, 
                    message = $"Constituency number {request.Constituencynumber} not found" 
                });
            }

            var district = await _context.Districts.FindAsync(constituency.Districtid);
            if (district == null || string.IsNullOrEmpty(district.DistrictId))
            {
                return BadRequest(new { 
                    success = false, 
                    message = $"District not found or district_id not set for constituency {request.Constituencynumber}" 
                });
            }

            // Generate FamilyUID: Constituency Number + District ID + Family Head Voter ID
            // Remove all non-digit characters from voterid for UID generation
            string digitsOnlyVoterId = new string((request.FamilyheadVoterid ?? "").Where(char.IsDigit).ToArray());
            string familyUid = $"{district.DistrictId}{request.Constituencynumber:D3}{digitsOnlyVoterId}";

            // 1. Check if family already exists based on family head name, voter ID, and mobile number
            var existingFamily = await _context.Families
                .FirstOrDefaultAsync(f => 
                    f.Familyheadname.ToLower() == request.Familyheadname.ToLower() &&
                    f.Voterid == request.FamilyheadVoterid &&
                    f.Contactnumber == request.FamilyContactnumber);

            Family family;
            bool isNewFamily = false;

            if (existingFamily != null)
            {
                // Family already exists - use existing family
                family = existingFamily;
                familyUid = existingFamily.Familyuid;
                _logger.LogInformation("Existing family found: {FamilyUid}, Name: {FamilyHeadName}",
                    familyUid, family.Familyheadname);

                foreach (var memberDto in request.FamilyMembers)
                {
                    // Generate memberUid as per your logic
                    string memberUid = GenerateMemberUid(familyUid, memberDto); // Implement this helper as needed

                    var existingMember = await _context.Familymembers
                        .FirstOrDefaultAsync(fm => fm.Familyuid == familyUid && fm.Familymemberuid == memberUid);

                    if (existingMember != null)
                    {
                        // Update member details
                        existingMember.Name = memberDto.Name;
                        existingMember.Gender = memberDto.Gender;
                        existingMember.Age = memberDto.Age;
                        existingMember.Voterid = memberDto.Voterid;
                        existingMember.Contactnumber = memberDto.Contactnumber;
                        existingMember.Serialnumber = memberDto.Serialnumber;
                        existingMember.Isminor = memberDto.Isminor;
                        existingMember.Isfamilyhead = memberDto.Isfamilyhead;
                        existingMember.Memberbookingstatus = (int)MemberBookingStatus.BookingInitiated;
                        _context.Familymembers.Update(existingMember);

                        // Check for existing booking for this member for the same slot/date
                        var existingBooking = await _context.Bookings
                            .FirstOrDefaultAsync(b => b.Familymemberuid == memberUid && b.Appointmentdate == request.Appointmentdate && b.Slotid == request.Slotid);

                        if (existingBooking != null)
                        {
                            // Update booking details
                            existingBooking.Cscid = request.Cscid;
                            existingBooking.Townid = request.Townid;
                            existingBooking.Constituencynumber = request.Constituencynumber;
                            existingBooking.Bookedby = karyakarta?.Id ?? Guid.Empty;
                            existingBooking.Bookingstatus = "Confirmed";
                            existingBooking.Bookingdate = DateOnly.FromDateTime(DateTime.Now);
                            _context.Bookings.Update(existingBooking);
                        }
                        else
                        {
                            // Create new booking for this member
                            var newBooking = new Booking
                            {
                                Id = Guid.NewGuid(),
                                Familyuid = familyUid,
                                Familymemberuid = memberUid,
                                Cscid = request.Cscid,
                                Townid = request.Townid,
                                Constituencynumber = request.Constituencynumber,
                                Slotid = request.Slotid,
                                Appointmentdate = request.Appointmentdate,
                                Bookedby = karyakarta?.Id ?? Guid.Empty,
                                Bookingstatus = "Confirmed",
                                Bookingdate = DateOnly.FromDateTime(DateTime.Now)
                            };
                            _context.Bookings.Add(newBooking);
                            existingMember.Memberbookingstatus = (int)MemberBookingStatus.Booked;
                        }
                    }
                    else
                    {
                        // Member doesn't exist - create new member and booking
                        var familyMember = new Familymember
                        {
                            Id = Guid.NewGuid(),
                            Familymemberuid = memberUid,
                            Familyuid = familyUid,
                            Name = memberDto.Name,
                            Gender = memberDto.Gender,
                            Age = memberDto.Age,
                            Voterid = memberDto.Voterid,
                            Isminor = memberDto.Isminor,
                            Isfamilyhead = memberDto.Isfamilyhead,
                            Contactnumber = memberDto.Contactnumber,
                            Serialnumber = memberDto.Serialnumber,
                            Memberbookingstatus = (int)MemberBookingStatus.BookingInitiated
                        };
                        _context.Familymembers.Add(familyMember);

                        var newBooking = new Booking
                        {
                            Id = Guid.NewGuid(),
                            Familyuid = familyUid,
                            Familymemberuid = memberUid,
                            Cscid = request.Cscid,
                            Townid = request.Townid,
                            Constituencynumber = request.Constituencynumber,
                            Slotid = request.Slotid,
                            Appointmentdate = request.Appointmentdate,
                            Bookedby = karyakarta?.Id ?? Guid.Empty,
                            Bookingstatus = "Confirmed",
                            Bookingdate = DateOnly.FromDateTime(DateTime.Now)
                        };
                        _context.Bookings.Add(newBooking);
                        familyMember.Memberbookingstatus = (int)MemberBookingStatus.Booked;
                    }
                }
            }
            else
            {
                // Create new family record
                family = new Family
                {
                    Id = Guid.NewGuid(),
                    Familyuid = familyUid,
                    Familyheadname = request.Familyheadname,
                    Contactnumber = request.FamilyContactnumber,
                    Townid = request.Townid,
                    Voterid = request.FamilyheadVoterid
                };

                _context.Families.Add(family);
                isNewFamily = true;
                _logger.LogInformation("New family prepared with ID: {FamilyId}, UID: {FamilyUid}", family.Id, familyUid);
                // 2. Create Family Members and Bookings
                var bookedMembers = new List<BookingMemberDetailsDto>();

                // Get current member count for this family to generate sequential member UIDs
                var currentMemberCount = await _context.Familymembers
                    .Where(fm => fm.Familyuid == familyUid)
                    .CountAsync();

                var memberCounter = currentMemberCount + 1;

                foreach (var memberDto in request.FamilyMembers)
                {
                    try
                    {

                        // Generate FamilyMemberUID: FamilyUID + Member Count + "M" (for minors)
                        string memberUid;
                        if (memberDto.Isminor)
                        {
                            memberUid = $"{familyUid}{memberCounter:D2}M";
                        }
                        else
                        {
                            memberUid = $"{familyUid}{memberCounter:D2}";
                        }

                        memberCounter++;

                        // Check if family member already exists
                        var existingMember = await _context.Familymembers
                            .FirstOrDefaultAsync(fm => fm.Familyuid == familyUid &&
                                                       fm.Familymemberuid == memberUid);

                        if (existingMember != null)
                        {
                            // Member already exists - check if they have an active booking
                            //var existingActiveBooking = await _context.Bookings
                            //    .Where(b => b.Familymemberuid == memberUid && 
                            //               b.Bookingstatus == "Confirmed" &&
                            //               b.Appointmentdate >= DateOnly.FromDateTime(DateTime.Now))
                            //    .FirstOrDefaultAsync();

                            //if (existingActiveBooking != null)
                            //{
                            //    errors.Add($"Member {memberDto.Name} already has an active booking on {existingActiveBooking.Appointmentdate:dd/MM/yyyy}");
                            //    _logger.LogWarning("Member {MemberName} already booked on {Date}", 
                            //        memberDto.Name, existingActiveBooking.Appointmentdate);
                            //    continue;
                            //}

                            //// Member exists but no active booking - update their details if needed and create booking
                            //existingMember.Name = memberDto.Name;
                            //existingMember.Gender = memberDto.Gender;
                            //existingMember.Age = memberDto.Age;
                            //existingMember.Voterid = memberDto.Voterid;
                            //existingMember.Contactnumber = memberDto.Contactnumber;
                            //existingMember.Serialnumber = memberDto.Serialnumber;
                            //existingMember.Memberbookingstatus = (int)MemberBookingStatus.BookingInitiated;

                            //_context.Familymembers.Update(existingMember);
                            //_logger.LogInformation("Existing member updated: {MemberName}, UID: {MemberUid}", 
                            //    memberDto.Name, memberUid);

                            //// Create booking for existing member
                            //var booking = new Booking
                            //{
                            //    Id = Guid.NewGuid(),
                            //    Familyuid = familyUid,
                            //    Familymemberuid = memberUid,
                            //    Cscid = request.Cscid,
                            //    Townid = request.Townid,
                            //    Constituencynumber = request.Constituencynumber,
                            //    Slotid = request.Slotid,
                            //    Appointmentdate = request.Appointmentdate,
                            //    Bookedby = request.Bookedby ?? Guid.Empty,
                            //    Bookingstatus = "Confirmed",
                            //    Bookingdate = DateOnly.FromDateTime(DateTime.Now)
                            //};

                            //_context.Bookings.Add(booking);

                            //// Update member status to Booked
                            //existingMember.Memberbookingstatus = (int)MemberBookingStatus.Booked;

                            //_logger.LogInformation("Booking prepared for existing member: {MemberName}, Booking ID: {BookingId}", 
                            //    memberDto.Name, booking.Id);

                            //// Add to response
                            //bookedMembers.Add(new BookingMemberDetailsDto
                            //{
                            //    BookingId = booking.Id,
                            //    FamilymemberId = existingMember.Id,
                            //    Familymemberuid = memberUid,
                            //    Name = memberDto.Name,
                            //    Gender = memberDto.Gender,
                            //    Age = memberDto.Age,
                            //    Voterid = memberDto.Voterid,
                            //    Isminor = memberDto.Isminor,
                            //    Isfamilyhead = memberDto.Isfamilyhead,
                            //    Serialnumber = memberDto.Serialnumber,
                            //    Slotid = request.Slotid,
                            //    Appointmentdate = request.Appointmentdate,
                            //    Bookingstatus = "Confirmed"
                            //});

                            continue;
                        }

                        // Member doesn't exist - create new member
                        var familyMember = new Familymember
                        {
                            Id = Guid.NewGuid(),
                            Familymemberuid = memberUid,
                            Familyuid = familyUid,
                            Name = memberDto.Name,
                            Gender = memberDto.Gender,
                            Age = memberDto.Age,
                            Voterid = memberDto.Voterid,
                            Isminor = memberDto.Isminor,
                            Isfamilyhead = memberDto.Isfamilyhead,
                            Contactnumber = memberDto.Contactnumber,
                            Serialnumber = memberDto.Serialnumber,
                            Memberbookingstatus = (int)MemberBookingStatus.BookingInitiated
                        };

                        _context.Familymembers.Add(familyMember);

                        _logger.LogInformation("New family member prepared: {MemberName}, UID: {MemberUid}", memberDto.Name, memberUid);

                        // Create booking for this new member
                        var newBooking = new Booking
                        {
                            Id = Guid.NewGuid(),
                            Familyuid = familyUid,
                            Familymemberuid = memberUid,
                            Cscid = request.Cscid,
                            Townid = request.Townid,
                            Constituencynumber = request.Constituencynumber,
                            Slotid = request.Slotid,
                            Appointmentdate = request.Appointmentdate,
                            Bookedby = karyakarta?.Id ?? Guid.Empty,
                            Bookingstatus = "Confirmed",
                            Bookingdate = DateOnly.FromDateTime(DateTime.Now)
                        };

                        _context.Bookings.Add(newBooking);

                        // Update member status to Booked
                        familyMember.Memberbookingstatus = (int)MemberBookingStatus.Booked;

                        _logger.LogInformation("Booking prepared for new member: {MemberName}, Booking ID: {BookingId}",
                            memberDto.Name, newBooking.Id);

                        // Add to response
                        bookedMembers.Add(new BookingMemberDetailsDto
                        {
                            BookingId = newBooking.Id,
                            FamilymemberId = familyMember.Id,
                            Familymemberuid = memberUid,
                            Name = memberDto.Name,
                            Gender = memberDto.Gender,
                            Age = memberDto.Age,
                            Voterid = memberDto.Voterid,
                            Isminor = memberDto.Isminor,
                            Isfamilyhead = memberDto.Isfamilyhead,
                            Serialnumber = memberDto.Serialnumber,
                            Slotid = request.Slotid,
                            Appointmentdate = request.Appointmentdate,
                            Bookingstatus = "Confirmed"
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error creating member/booking for: {MemberName}", memberDto.Name);
                        errors.Add($"Failed to create booking for {memberDto.Name}: {ex.Message}");
                    }
                }
            }

            

            // Commit transaction if all successful
            if (!errors.Any())
            {
                // Save all changes in one transaction
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                string familyMessage = isNewFamily 
                    ? $"New family created with UID: {familyUid}" 
                    : $"Existing family found with UID: {familyUid}";

                response.Success = true;
                response.Message = $"{familyMessage}. Successfully booked Family Id {family.Id}.";
                response.Data = new FamilyBookingDetailsDto
                {
                    FamilyId = family.Id,
                    Familyuid = familyUid,
                    Familyheadname = request.Familyheadname,
                    Contactnumber = request.FamilyContactnumber,
                    Townid = request.Townid,
                    KaryakartaId = karyakarta?.Id ?? Guid.Empty,
                    KaryakartaName = karyakarta?.Name ?? "N/A",
                    IsFirstBookingInTown = isFirstBookingInTown,
                };

                _logger.LogInformation("Family booking completed successfully for family: {FamilyUid}", familyUid);
                return Ok(response);
            }
            else
            {
                await transaction.RollbackAsync();
                response.Success = false;
                response.Message = "Family booking partially failed";
                response.Errors = errors;
                _logger.LogWarning("Family booking rolled back due to errors");
                return BadRequest(response);
            }
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error creating family booking");
            
            response.Success = false;
            response.Message = "Failed to create family booking";
            response.Errors.Add($"Error: {ex.Message}");
            
            if (ex.InnerException != null)
            {
                response.Errors.Add($"Inner Error: {ex.InnerException.Message}");
            }
            
            return StatusCode(500, response);
        }
    }

    private string GenerateMemberUid(string familyUid, BookingFamilyMemberDto memberDto)
    {
        // Get the current count of members for this family from the database
        // This method is not async, so we assume the count is passed in or pre-fetched in the calling method for best practice.
        // For now, let's fetch synchronously (not recommended for production, but matches the signature)
        int memberCount = 0;
        try
        {
            // Use a new context instance to avoid deadlocks if called inside an async context
            using (var context = new Panjab_HCB.Data.ApplicationDbContext())
            {
                memberCount = context.Familymembers.Count(fm => fm.Familyuid == familyUid);
            }
        }
        catch
        {
            // fallback to 0 if error
            memberCount = 0;
        }
        int nextMemberNumber = memberCount + 1;
        string suffix = memberDto.Isminor ? "M" : string.Empty;
        string memberUid = $"{familyUid}{nextMemberNumber:D2}{suffix}";
        return memberUid;
    }

    /// <summary>
    /// Rebook appointments for existing family members who missed their previous booking
    /// </summary>
    [HttpPost("rebook")]
    public async Task<ActionResult<RebookingResponseDto>> RebookFamily(RebookingRequestDto request)
    {
        _logger.LogInformation("Rebooking for family: {FamilyUid}", request.Familyuid);

        var response = new RebookingResponseDto();
        var errors = new List<string>();

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Validate family exists
            var family = await _context.Families
                .FirstOrDefaultAsync(f => f.Familyuid == request.Familyuid);

            if (family == null)
            {
                response.Success = false;
                response.Message = $"Family with UID {request.Familyuid} not found";
                response.Errors.Add("Family does not exist in system");
                return NotFound(response);
            }

            // Get family members to rebook
            List<Familymember> membersToRebook;
            
            if (request.Familymemberuids == null || !request.Familymemberuids.Any())
            {
                // Rebook all family members
                membersToRebook = await _context.Familymembers
                    .Where(fm => fm.Familyuid == request.Familyuid)
                    .ToListAsync();
                
                _logger.LogInformation("Rebooking entire family: {FamilyUid}, Members: {Count}", 
                    request.Familyuid, membersToRebook.Count);
            }
            else
            {
                // Rebook specific members
                membersToRebook = await _context.Familymembers
                    .Where(fm => fm.Familyuid == request.Familyuid && 
                                 request.Familymemberuids.Contains(fm.Familymemberuid))
                    .ToListAsync();
                
                _logger.LogInformation("Rebooking {Count} members from family: {FamilyUid}", 
                    membersToRebook.Count, request.Familyuid);
            }

            if (!membersToRebook.Any())
            {
                response.Success = false;
                response.Message = "No family members found to rebook";
                response.Errors.Add("No matching family members in system");
                return NotFound(response);
            }

            // Get first member's existing booking to fetch default values
            var firstMemberBooking = await _context.Bookings
                .Where(b => b.Familyuid == request.Familyuid && 
                           b.Familymemberuid == membersToRebook.First().Familymemberuid)
                .OrderByDescending(b => b.Bookingdate)
                .FirstOrDefaultAsync();

            if (firstMemberBooking == null)
            {
                response.Success = false;
                response.Message = "No previous booking found for family members";
                response.Errors.Add("Cannot rebook family with no existing bookings");
                return BadRequest(response);
            }

            // Use provided values or default to existing booking values
            var newCscid = request.Cscid ?? firstMemberBooking.Cscid;
            var newSlotid = request.Slotid ?? firstMemberBooking.Slotid;
            var newAppointmentdate = request.Appointmentdate ?? firstMemberBooking.Appointmentdate;
            var newTownid = family.Townid; // Always use family's town
            var newConstituencynumber = firstMemberBooking.Constituencynumber;
            var newBookedby = firstMemberBooking.Bookedby;

            // Validate new slot if provided
            if (request.Slotid.HasValue)
            {
                var slotExists = await _context.Bookingslots.AnyAsync(s => s.Id == request.Slotid.Value);
                if (!slotExists)
                {
                    response.Success = false;
                    response.Message = "Invalid slot ID";
                    response.Errors.Add($"Slot with ID {request.Slotid} does not exist");
                    return BadRequest(response);
                }
            }

            // Handle Karyakarta if name provided
            if (!string.IsNullOrWhiteSpace(request.KaryakartaName))
            {
                var karyakarta = await _context.Karyakarta
                    .FirstOrDefaultAsync(k => k.Name.ToLower() == request.KaryakartaName.ToLower());

                if (karyakarta == null)
                {
                    karyakarta = new Karyakartum
                    {
                        Id = Guid.NewGuid(),
                        Name = request.KaryakartaName,
                        Assignedtownid = newTownid.ToString()
                    };
                    _context.Karyakarta.Add(karyakarta);
                    await _context.SaveChangesAsync();
                }
                
                newBookedby = karyakarta.Id;
            }

            var rebookedMembers = new List<RebookedMemberDto>();

            foreach (var member in membersToRebook)
            {
                try
                {
                    // Find previous booking for this member (if exists)
                    var previousBooking = await _context.Bookings
                        .Where(b => b.Familyuid == request.Familyuid && 
                                   b.Familymemberuid == member.Familymemberuid)
                        .OrderByDescending(b => b.Bookingdate)
                        .FirstOrDefaultAsync();

                    string previousStatus = previousBooking?.Bookingstatus ?? "No Previous Booking";
                    Guid? oldBookingId = previousBooking?.Id;

                    // Update previous booking status to "Rebooked" if exists
                    if (previousBooking != null && previousBooking.Bookingstatus != "Completed")
                    {
                        previousBooking.Bookingstatus = "Rebooked";
                        _context.Bookings.Update(previousBooking);
                        await _context.SaveChangesAsync();
                    }

                    // Create new booking with updated or existing values
                    var newBooking = new Booking
                    {
                        Id = Guid.NewGuid(),
                        Familyuid = request.Familyuid,
                        Familymemberuid = member.Familymemberuid,
                        Cscid = newCscid,
                        Townid = newTownid,
                        Constituencynumber = newConstituencynumber,
                        Slotid = newSlotid,
                        Appointmentdate = newAppointmentdate,
                        Bookedby = newBookedby,
                        Bookingstatus = "BookingInitiated",
                        Bookingdate = DateOnly.FromDateTime(DateTime.Now)
                    };

                    _context.Bookings.Add(newBooking);
                    await _context.SaveChangesAsync();

                    // Update booking status to Confirmed after successful save
                    newBooking.Bookingstatus = "Confirmed";
                    
                    // Update member status to Booked
                    member.Memberbookingstatus = (int)MemberBookingStatus.Booked;
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Rebooked member: {MemberName}, New Booking ID: {BookingId}", 
                        member.Name, newBooking.Id);

                    rebookedMembers.Add(new RebookedMemberDto
                    {
                        NewBookingId = newBooking.Id,
                        OldBookingId = oldBookingId,
                        Familymemberuid = member.Familymemberuid,
                        Name = member.Name,
                        Slotid = newSlotid,
                        Appointmentdate = newAppointmentdate,
                        PreviousStatus = previousStatus,
                        NewStatus = "Confirmed"
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error rebooking member: {MemberName}", member.Name);
                    errors.Add($"Failed to rebook {member.Name}: {ex.Message}");
                }
            }

            if (!errors.Any())
            {
                await transaction.CommitAsync();

                response.Success = true;
                response.Message = $"Successfully rebooked {rebookedMembers.Count} member(s) for family {request.Familyuid}";
                response.Data = new RebookingDetailsDto
                {
                    Familyuid = request.Familyuid,
                    Familyheadname = family.Familyheadname,
                    RebookedMembersCount = rebookedMembers.Count,
                    RebookedMembers = rebookedMembers
                };

                _logger.LogInformation("Rebooking completed successfully for family: {FamilyUid}", request.Familyuid);
                return Ok(response);
            }
            else
            {
                await transaction.RollbackAsync();
                response.Success = false;
                response.Message = "Rebooking partially failed";
                response.Errors = errors;
                _logger.LogWarning("Rebooking rolled back due to errors");
                return BadRequest(response);
            }
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error rebooking family");
            
            response.Success = false;
            response.Message = "Failed to rebook family";
            response.Errors.Add($"Error: {ex.Message}");
            
            if (ex.InnerException != null)
            {
                response.Errors.Add($"Inner Error: {ex.InnerException.Message}");
            }
            
            return StatusCode(500, response);
        }
    }

    /// <summary>
    /// Get center availability based on fixed capacity of 50 per center per day
    /// Returns remaining count for a center on a specific date
    /// </summary>
    [HttpGet("center-availability")]
    public async Task<ActionResult<object>> GetCenterAvailability(
        [FromQuery] Guid cscid,
        [FromQuery] DateOnly appointmentdate)
    {
        _logger.LogInformation("Getting center availability for Center: {CscId}, Date: {Date}", cscid, appointmentdate);

        try
        {
            const int maxCenterCapacity = 50;

            // Validate center exists
            var center = await _context.Centers.FindAsync(cscid);
            if (center == null)
            {
                _logger.LogWarning("Center with ID {CscId} not found", cscid);
                return NotFound(new { message = $"Center with ID {cscid} not found" });
            }

            // Get total confirmed bookings for this center and date
            // Each booking represents one family member
            var bookedCount = await _context.Bookings
                .Where(b => b.Cscid == cscid &&
                           b.Appointmentdate == appointmentdate &&
                           b.Bookingstatus == "Confirmed")
                .CountAsync();

            int remainingCount = maxCenterCapacity - bookedCount;
            decimal utilization = maxCenterCapacity > 0 ? (decimal)bookedCount / maxCenterCapacity * 100 : 0;
            bool isAvailable = remainingCount > 0;

            string status;
            if (remainingCount <= 0)
            {
                status = "Full";
            }
            else if (remainingCount <= maxCenterCapacity * 0.2m) // Less than 20% remaining
            {
                status = "Limited";
            }
            else
            {
                status = "Available";
            }

            var response = new
            {
                cscid = cscid,
                centerName = center.Name!,
                centerUid = center.CenterUid,
                appointmentdate = appointmentdate,
                maxCapacity = maxCenterCapacity,
                bookedCount = bookedCount,
                remainingCount = remainingCount,
                utilizationPercentage = Math.Round(utilization, 2),
                isAvailable = isAvailable,
                status = status
            };

            _logger.LogInformation("Center availability: {Remaining}/{MaxCapacity} slots remaining for center {CenterName}",
                remainingCount, maxCenterCapacity, center.Name);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting center availability");
            return StatusCode(500, new { message = "Failed to get center availability", error = ex.Message });
        }
    }

    /// <summary>
    /// Get slot availability for a specific center and date
    /// Shows available slots, booked count, and remaining capacity
    /// </summary>
    [HttpGet("slot-availability")]
    public async Task<ActionResult<SlotAvailabilityResponseDto>> GetSlotAvailability(
        [FromQuery] Guid cscid,
        [FromQuery] DateOnly appointmentdate)
    {
        _logger.LogInformation("Getting slot availability for Center: {CscId}, Date: {Date}", cscid, appointmentdate);

        try
        {
            // Validate center exists
            var center = await _context.Centers.FindAsync(cscid);
            if (center == null)
            {
                _logger.LogWarning("Center with ID {CscId} not found", cscid);
                return NotFound(new { message = $"Center with ID {cscid} not found" });
            }

            // Get all active slots
            var allSlots = await _context.Bookingslots
                .Where(s => s.IsActive == true)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            if (!allSlots.Any())
            {
                return Ok(new SlotAvailabilityResponseDto
                {
                    Cscid = cscid,
                    CenterName = center.Name ?? "N/A",
                    Appointmentdate = appointmentdate,
                    TotalSlotsAvailable = 0,
                    TotalCapacity = 0,
                    TotalBooked = 0,
                    TotalRemaining = 0,
                    Slots = new List<SlotDetailDto>()
                });
            }

            // Get all confirmed bookings for this center and date
            // Note: Each booking record represents ONE family member
            // So if a family of 4 books, that's 4 separate booking records
            var bookings = await _context.Bookings
                .Where(b => b.Cscid == cscid &&
                           b.Appointmentdate == appointmentdate &&
                           b.Bookingstatus == "Confirmed")
                .GroupBy(b => b.Slotid)
                .Select(g => new { SlotId = g.Key, Count = g.Count() })
                .ToListAsync();

            var bookingDict = bookings.ToDictionary(b => b.SlotId, b => b.Count);

            // Calculate slot details
            var slotDetails = new List<SlotDetailDto>();
            int totalCapacity = 0;
            int totalBooked = 0;
            int slotsAvailable = 0;

            foreach (var slot in allSlots)
            {
                int bookedCount = bookingDict.ContainsKey(slot.Id) ? bookingDict[slot.Id] : 0;
                int remainingCount = slot.MaxCount - bookedCount;
                decimal utilization = slot.MaxCount > 0 ? (decimal)bookedCount / slot.MaxCount * 100 : 0;
                bool isAvailable = remainingCount > 0;

                string status;
                if (!slot.IsActive.GetValueOrDefault())
                {
                    status = "Inactive";
                }
                else if (remainingCount <= 0)
                {
                    status = "Full";
                }
                else if (remainingCount <= slot.MaxCount * 0.2m) // Less than 20% remaining
                {
                    status = "Limited";
                }
                else
                {
                    status = "Available";
                }

                if (isAvailable) slotsAvailable++;
                totalCapacity += slot.MaxCount;
                totalBooked += bookedCount;

                slotDetails.Add(new SlotDetailDto
                {
                    SlotId = slot.Id,
                    SlotName = slot.Name,
                    StartTime = slot.StartTime,
                    EndTime = slot.EndTime,
                    TimeRange = FormatTimeRange(slot.StartTime, slot.EndTime),
                    MaxCount = slot.MaxCount,
                    BookedCount = bookedCount,
                    RemainingCount = remainingCount,
                    UtilizationPercentage = Math.Round(utilization, 2),
                    IsAvailable = isAvailable,
                    IsActive = slot.IsActive.GetValueOrDefault(),
                    Status = status
                });
            }

            var response = new SlotAvailabilityResponseDto
            {
                Cscid = cscid,
                CenterName = center.Name!,
                Appointmentdate = appointmentdate,
                TotalSlotsAvailable = slotsAvailable,
                TotalCapacity = totalCapacity,
                TotalBooked = totalBooked,
                TotalRemaining = totalCapacity - totalBooked,
                Slots = slotDetails
            };

            _logger.LogInformation("Slot availability retrieved: {SlotsAvailable}/{TotalSlots} slots available, {Remaining}/{TotalCapacity} capacity",
                slotsAvailable, allSlots.Count, response.TotalRemaining, totalCapacity);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting slot availability");
            return StatusCode(500, new { message = "Failed to get slot availability", error = ex.Message });
        }
    }

    /// <summary>
    /// Helper method to format time range as readable string
    /// </summary>
    private string FormatTimeRange(TimeSpan startTime, TimeSpan endTime)
    {
        var start = DateTime.Today.Add(startTime);
        var end = DateTime.Today.Add(endTime);
        return $"{start:hh:mm tt} - {end:hh:mm tt}";
    }

    /// <summary>
    /// Cancel a booking and revert member status to NotBooked
    /// </summary>
    /// <param name="bookingId">The booking ID to cancel</param>
    [HttpPut("Cancel/{bookingId}")]
    public async Task<ActionResult<object>> CancelBooking(Guid bookingId)
    {
        _logger.LogInformation("Cancelling booking: {BookingId}", bookingId);

        try
        {
            var booking = await _context.Bookings.FindAsync(bookingId);

            if (booking == null)
            {
                return NotFound(new { message = $"Booking with ID {bookingId} not found" });
            }

            if (booking.Bookingstatus == "Cancelled")
            {
                return BadRequest(new { message = "Booking is already cancelled" });
            }

            if (booking.Bookingstatus == "Completed")
            {
                return BadRequest(new { message = "Cannot cancel a completed booking" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update booking status
                string previousStatus = booking.Bookingstatus;
                booking.Bookingstatus = "Cancelled";
                _context.Bookings.Update(booking);
                await _context.SaveChangesAsync();

                // Update member status back to NotBooked
                var member = await _context.Familymembers
                    .FirstOrDefaultAsync(fm => fm.Familymemberuid == booking.Familymemberuid);

                if (member != null)
                {
                    member.Memberbookingstatus = (int)MemberBookingStatus.NotBooked;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                _logger.LogInformation("Booking cancelled: {BookingId}, Member status reverted to NotBooked", bookingId);

                return Ok(new
                {
                    success = true,
                    message = "Booking cancelled successfully",
                    bookingId = bookingId,
                    familyMemberUid = booking.Familymemberuid,
                    previousStatus = previousStatus,
                    newStatus = "Cancelled",
                    memberStatus = "NotBooked"
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling booking: {BookingId}", bookingId);
            return StatusCode(500, new { message = "Failed to cancel booking", error = ex.Message });
        }
    }

    /// <summary>
    /// Mark booking as completed and update member status to HealthCardGenerated
    /// </summary>
    /// <param name="bookingId">The booking ID to complete</param>
    [HttpPut("Complete/{bookingId}")]
    public async Task<ActionResult<object>> CompleteBooking(Guid bookingId)
    {
        _logger.LogInformation("Completing booking: {BookingId}", bookingId);

        try
        {
            var booking = await _context.Bookings.FindAsync(bookingId);

            if (booking == null)
            {
                return NotFound(new { message = $"Booking with ID {bookingId} not found" });
            }

            if (booking.Bookingstatus == "Completed")
            {
                return BadRequest(new { message = "Booking is already completed" });
            }

            if (booking.Bookingstatus == "Cancelled")
            {
                return BadRequest(new { message = "Cannot complete a cancelled booking" });
            }

            // Validate appointment date has passed
            if (booking.Appointmentdate > DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest(new 
                { 
                    message = "Cannot complete booking before appointment date",
                    appointmentDate = booking.Appointmentdate.ToString("dd/MM/yyyy"),
                    today = DateOnly.FromDateTime(DateTime.Now).ToString("dd/MM/yyyy")
                });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update booking status
                string previousStatus = booking.Bookingstatus;
                booking.Bookingstatus = "Completed";
                _context.Bookings.Update(booking);
                await _context.SaveChangesAsync();

                // Update member status to HealthCardGenerated
                var member = await _context.Familymembers
                    .FirstOrDefaultAsync(fm => fm.Familymemberuid == booking.Familymemberuid);

                if (member != null)
                {
                    member.Memberbookingstatus = (int)MemberBookingStatus.HealthCardGenerated;
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                _logger.LogInformation("Booking completed: {BookingId}, Member status updated to HealthCardGenerated", bookingId);

                return Ok(new
                {
                    success = true,
                    message = "Booking completed successfully. Health card can now be generated.",
                    bookingId = bookingId,
                    familyMemberUid = booking.Familymemberuid,
                    previousStatus = previousStatus,
                    newStatus = "Completed",
                    memberStatus = "HealthCardGenerated",
                    appointmentDate = booking.Appointmentdate.ToString("dd/MM/yyyy")
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing booking: {BookingId}", bookingId);
            return StatusCode(500, new { message = "Failed to complete booking", error = ex.Message });
        }
    }

    /// <summary>
    /// Update member booking status directly
    /// </summary>
    [HttpPut("UpdateMemberStatus/{familyMemberUid}")]
    public async Task<ActionResult<object>> UpdateMemberStatus(
        string familyMemberUid, 
        [FromQuery] int status)
    {
        _logger.LogInformation("Updating member status: {MemberUid} to {Status}", familyMemberUid, status);

        try
        {
            // Validate status value
            if (!Enum.IsDefined(typeof(MemberBookingStatus), status))
            {
                return BadRequest(new 
                { 
                    message = "Invalid status value",
                    validStatuses = new
                    {
                        Booked = 1,
                        NotBooked = 2,
                        BookingInitiated = 3,
                        DatePassedNotBooked = 4,
                        HealthCardGenerated = 5
                    }
                });
            }

            var member = await _context.Familymembers
                .FirstOrDefaultAsync(fm => fm.Familymemberuid == familyMemberUid);

            if (member == null)
            {
                return NotFound(new { message = $"Family member with UID {familyMemberUid} not found" });
            }

            int? previousStatus = member.Memberbookingstatus;
            member.Memberbookingstatus = status;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Member status updated: {MemberUid} from {OldStatus} to {NewStatus}", 
                familyMemberUid, previousStatus, status);

            return Ok(new
            {
                success = true,
                message = "Member status updated successfully",
                familyMemberUid = familyMemberUid,
                memberName = member.Name,
                previousStatus = previousStatus.HasValue ? Enum.GetName(typeof(MemberBookingStatus), previousStatus.Value) : "None",
                newStatus = Enum.GetName(typeof(MemberBookingStatus), status)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member status: {MemberUid}", familyMemberUid);
            return StatusCode(500, new { message = "Failed to update member status", error = ex.Message });
        }
    }

    /// <summary>
    /// Check if a member can make a booking (validation endpoint)
    /// </summary>
    [HttpGet("CanBook/{familyMemberUid}")]
    public async Task<ActionResult<object>> CanMemberBook(string familyMemberUid)
    {
        try
        {
            var member = await _context.Familymembers
                .FirstOrDefaultAsync(fm => fm.Familymemberuid == familyMemberUid);

            if (member == null)
            {
                return NotFound(new { message = $"Family member with UID {familyMemberUid} not found" });
            }

            // Check for active bookings
            var activeBooking = await _context.Bookings
                .Where(b => b.Familymemberuid == familyMemberUid && 
                           b.Bookingstatus == "Confirmed" &&
                           b.Appointmentdate >= DateOnly.FromDateTime(DateTime.Now))
                .OrderBy(b => b.Appointmentdate)
                .FirstOrDefaultAsync();

            bool canBook = activeBooking == null;
            string reason = "";

            if (!canBook)
            {
                reason = $"Member already has an active booking on {activeBooking!.Appointmentdate:dd/MM/yyyy}";
            }
            else if (member.Memberbookingstatus == (int)MemberBookingStatus.Booked)
            {
                canBook = false;
                reason = "Member status is already 'Booked'";
            }
            else if (member.Memberbookingstatus == (int)MemberBookingStatus.HealthCardGenerated)
            {
                canBook = false;
                reason = "Health card already generated for this member";
            }

            return Ok(new
            {
                canBook = canBook,
                familyMemberUid = familyMemberUid,
                memberName = member.Name,
                currentStatus = member.Memberbookingstatus.HasValue 
                    ? Enum.GetName(typeof(MemberBookingStatus), member.Memberbookingstatus.Value) 
                    : "NotBooked",
                reason = reason,
                activeBooking = activeBooking != null ? new
                {
                    bookingId = activeBooking.Id,
                    appointmentDate = activeBooking.Appointmentdate.ToString("dd/MM/yyyy"),
                    status = activeBooking.Bookingstatus
                } : null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if member can book: {MemberUid}", familyMemberUid);
            return StatusCode(500, new { message = "Failed to check booking eligibility", error = ex.Message });
        }
    }

    /// <summary>
    /// Acknowledge booking by CSC - Update booking status to HealthCareBooked and set acknowledgement number
    /// </summary>
    /// <param name="familyMemberUid">Family member UID</param>
    /// <param name="acknowledgementNumber">Acknowledgement number from CSC</param>
    [HttpPut("AcknowledgeByCSC/{familyMemberUid}")]
    public async Task<ActionResult<object>> AcknowledgeByCSC(
        string familyMemberUid,
        [FromQuery] string acknowledgementNumber)
    {
        _logger.LogInformation("Acknowledging booking by CSC for member: {MemberUid}, Acknowledgement: {AckNumber}", 
            familyMemberUid, acknowledgementNumber);

        try
        {
            // Validate acknowledgement number is provided
            if (string.IsNullOrWhiteSpace(acknowledgementNumber))
            {
                return BadRequest(new { message = "Acknowledgement number is required" });
            }

            // Find the most recent confirmed booking for this family member
            var booking = await _context.Bookings
                .Where(b => b.Familymemberuid == familyMemberUid && 
                           b.Bookingstatus == "Confirmed")
                .OrderByDescending(b => b.Bookingdate)
                .FirstOrDefaultAsync();

            if (booking == null)
            {
                return NotFound(new { message = $"No confirmed booking found for family member UID: {familyMemberUid}" });
            }

            // Check if already acknowledged
            if (booking.Bookingstatus == "Completed")
            {
                return BadRequest(new 
                { 
                    message = "Booking has already been acknowledged",
                    bookingId = booking.Id,
                    acknowledgementNumber = booking.AcknowledgementNumber,
                    status = booking.Bookingstatus
                });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update booking status and acknowledgement number
                string previousStatus = booking.Bookingstatus;
                booking.Bookingstatus = "Completed";
                booking.AcknowledgementNumber = acknowledgementNumber;
                
                _context.Bookings.Update(booking);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation("Booking acknowledged by CSC: {BookingId}, Status: {Status}, Acknowledgement: {AckNumber}", 
                    booking.Id, booking.Bookingstatus, acknowledgementNumber);

                return Ok(new
                {
                    success = true,
                    message = "Booking acknowledged successfully by CSC",
                    bookingId = booking.Id,
                    familyMemberUid = familyMemberUid,
                    previousStatus = previousStatus,
                    newStatus = "Completed",
                    acknowledgementNumber = acknowledgementNumber,
                    appointmentDate = booking.Appointmentdate.ToString("dd/MM/yyyy")
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error acknowledging booking by CSC for member: {MemberUid}", familyMemberUid);
            return StatusCode(500, new { message = "Failed to acknowledge booking", error = ex.Message });
        }
    }

    /// <summary>
    /// Get bookings by Family UID or Family Member UID with member details
    /// If familyUid is provided, returns all bookings for that family
    /// If familyMemberUid is provided, returns bookings for that specific member
    /// At least one parameter must be provided
    /// </summary>
    /// <param name="familyUid">Optional: Family UID to get all family member bookings</param>
    /// <param name="familyMemberUid">Optional: Family Member UID to get specific member bookings</param>
    [HttpGet("GetByFamily")]
    public async Task<ActionResult<object>> GetBookingsByFamily(
        [FromQuery] string? familyUid = null,
        [FromQuery] string? familyMemberUid = null)
    {
        try
        {
            // Validate that at least one parameter is provided
            if (string.IsNullOrWhiteSpace(familyUid) && string.IsNullOrWhiteSpace(familyMemberUid))
            {
                return BadRequest(new { message = "Either familyUid or familyMemberUid must be provided" });
            }

            // Start with join between Bookings, Familymembers, and Families
            var query = _context.Bookings
                .Join(_context.Familymembers,
                    b => b.Familymemberuid,
                    fm => fm.Familymemberuid,
                    (b, fm) => new { Booking = b, FamilyMember = fm })
                .Join(_context.Families,
                    x => x.Booking.Familyuid,
                    f => f.Familyuid,
                    (x, f) => new { x.Booking, x.FamilyMember, Family = f });

            // Filter by familyUid if provided
            if (!string.IsNullOrWhiteSpace(familyUid))
            {
                query = query.Where(x => x.Booking.Familyuid == familyUid);
                _logger.LogInformation("Getting bookings for family: {FamilyUid}", familyUid);
            }
            // Filter by familyMemberUid if provided (and familyUid is not provided)
            else if (!string.IsNullOrWhiteSpace(familyMemberUid))
            {
                query = query.Where(x => x.Booking.Familymemberuid == familyMemberUid);
                _logger.LogInformation("Getting bookings for family member: {FamilyMemberUid}", familyMemberUid);
            }

            var bookingsWithMembers = await query
                .OrderByDescending(x => x.Booking.Bookingdate)
                .Select(x => new
                {
                    // Booking details
                    BookingId = x.Booking.Id,
                    Familyuid = x.Booking.Familyuid,
                    Familymemberuid = x.Booking.Familymemberuid,
                    Cscid = x.Booking.Cscid,
                    Townid = x.Booking.Townid,
                    Constituencynumber = x.Booking.Constituencynumber,
                    Slotid = x.Booking.Slotid,
                    Appointmentdate = x.Booking.Appointmentdate,
                    Bookedby = x.Booking.Bookedby,
                    Bookingstatus = x.Booking.Bookingstatus,
                    Bookingdate = x.Booking.Bookingdate,
                    AcknowledgementNumber = x.Booking.AcknowledgementNumber,
                    
                    // Family details
                    FamilyId = x.Family.Id,
                    FamilyHeadName = x.Family.Familyheadname,
                    FamilyContactNumber = x.Family.Contactnumber,
                    FamilyVoterId = x.Family.Voterid,
                    
                    // Family member details
                    MemberId = x.FamilyMember.Id,
                    MemberName = x.FamilyMember.Name,
                    MemberGender = x.FamilyMember.Gender,
                    MemberAge = x.FamilyMember.Age,
                    MemberVoterid = x.FamilyMember.Voterid,
                    MemberContactnumber = x.FamilyMember.Contactnumber,
                    MemberIsminor = x.FamilyMember.Isminor,
                    MemberIsfamilyhead = x.FamilyMember.Isfamilyhead,
                    MemberSerialnumber = x.FamilyMember.Serialnumber,
                    MemberBookingstatus = x.FamilyMember.Memberbookingstatus
                })
                .ToListAsync();

            if (!bookingsWithMembers.Any())
            {
                var identifier = !string.IsNullOrWhiteSpace(familyUid) 
                    ? $"family UID: {familyUid}" 
                    : $"family member UID: {familyMemberUid}";
                
                return NotFound(new 
                { 
                    message = $"No bookings found for {identifier}",
                    familyUid = familyUid,
                    familyMemberUid = familyMemberUid
                });
            }

            _logger.LogInformation("Found {Count} booking(s) with member details", bookingsWithMembers.Count);

            return Ok(new
            {
                success = true,
                count = bookingsWithMembers.Count,
                familyUid = familyUid,
                familyMemberUid = familyMemberUid,
                bookings = bookingsWithMembers
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting bookings for family: {FamilyUid}, member: {FamilyMemberUid}", 
                familyUid, familyMemberUid);
            return StatusCode(500, new { message = "Failed to get bookings", error = ex.Message });
        }
    }
}
