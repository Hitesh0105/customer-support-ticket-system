using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.API.DTOs;
using SupportTicket.API.Models;
using SupportTicket.API.Repositories;
using System;

namespace SupportTicket.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly TicketRepository _ticketRepo;
        public TicketController(TicketRepository ticketrepo)
        {
            _ticketRepo = ticketrepo;
        }
        [HttpPost]
        public async Task<IActionResult> CreateTicket(CreateTicketDto ticketDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var ticket = new Ticket
                {
                    TicketNumber = _ticketRepo.GenerateTicketNumber(),
                    Subject = ticketDTO.Subject,
                    Description = ticketDTO.Description,
                    Priority = ticketDTO.Priority,
                    Status = "Open",
                    CreatedBy = ticketDTO.CreatedBy,
                    CreatedDate = DateTime.UtcNow
                };
                var result = await _ticketRepo.CreateTicket(ticket);
                return Ok(result);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                {
                    message = "Error creating ticket",
                    error = ex.Message
                });
            }
           
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets(int userId, string role)
        {
            try
            {
                var tickets = await _ticketRepo.GetTickets(userId, role);
                return Ok(tickets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error retrieving tickets",
                    error = ex.Message
                });
            }

        }

        [HttpGet("{ticketId}")]
        public async Task<IActionResult>GetTicketDetails(int ticketId)
        {
            try
            {
                var result = await _ticketRepo.GetTicketDetails(ticketId);
                if (result == null)
                {
                    return NotFound();
                }
                return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new
                {
                    message="Error while fetching ticket details",
                    error=ex.Message,
                });
            }
        }

        [HttpPut("assign")]
        public async Task<IActionResult> AssignTicket(AssignTicketDto assignTicket)
        {
            try
            {
                var result = await _ticketRepo.AssignTicket(assignTicket.TicketId, assignTicket.AdminId);
                if (!result)
                {
                    return NotFound("Ticket not found");
                }
                return Ok("Ticket Assigned Successfully");
            }

            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error assigning ticket",
                    error = ex.Message
                });
            }
        }

        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus(UpdateTicketStatusDto updateTicket)
        {
            try
            {
                var result = await _ticketRepo.UpdateTicketStatus(updateTicket);
                if (!result)
                    return NotFound();
                return Ok("Status updated");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }

        [HttpPost("comment")]
        public async Task<IActionResult>AddComment(AddCommentDto addComment)
        {
            try
            {
                await _ticketRepo.AddComment(addComment);
                return Ok("Comments added Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error while adding comment",
                    error = ex.Message
                });
            }
        }
    }
}
