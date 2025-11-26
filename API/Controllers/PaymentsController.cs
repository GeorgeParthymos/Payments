using System;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Persistence;

namespace API.Controllers;

public class PaymentsController(PaymentSystemDbContext context) : BaseAPIController
{
    [HttpGet]
    public async Task<ActionResult<List<Card>>>GetCards()
    {
        //When the HTTP request comes in it is going to pass the request to a separate thread (request delegate). That thread is going to 
        //be responsible for going to the database and retrieve the data. In the meantime the original thread can handle other requests.  
        return await context.Cards.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Card>>GetCardDetails(Guid id)
    {
        try
        {
            var card = await context.Cards.FindAsync(id.ToString());

            if(card == null)
            {
                return NotFound();
            }

            return card;   
        }

        catch(Exception ex)
        {
            var logger = context.GetService<ILogger<Program>>();
            logger.LogError(ex, "An error occured during the fetching of the card");
            return BadRequest();
        }   
    }
}
