using AssessmentWebAPI.Infrastructure;
using AssessmentWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssessmentWebAPI;

[ApiController, Route("api/[controller]")]
public class PurchaseDetailItemsController(MasterContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await context.PurchaseDetailItemsWithLineNumbers
            .FromSqlRaw("EXEC GET_PURCHASE_DETAILS_WITH_LINE_NUMBERS").ToListAsync());
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get([FromRoute] long id)
    {
        var purchaseDetailItem = await context.PurchaseDetailItems.FindAsync(id);
        return purchaseDetailItem != null ? Ok(purchaseDetailItem) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PurchaseDetailItem purchaseDetailItem)
    {
        await context.PurchaseDetailItems.AddAsync(purchaseDetailItem);
        await context.SaveChangesAsync();
        return CreatedAtAction(
            actionName: nameof(Get),
            routeValues: new { purchaseDetailItem.PurchaseDetailItemAutoId },
            value: purchaseDetailItem
        );
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Put([FromRoute] long id, [FromBody] PurchaseDetailItem purchaseDetailItem)
    {
        if (id != purchaseDetailItem.PurchaseDetailItemAutoId)
        {
            return BadRequest("The ID in the URL does not match the ID in the payload.");
        }

        context.Entry(purchaseDetailItem).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }
}