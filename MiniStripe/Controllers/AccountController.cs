using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MiniStripe.Data;
using MiniStripe.Domain;
using MiniStripe.DTOs;

namespace MiniStripe.Controllers
{
    [ApiController]
    [Route("/accounts")]
    public class AccountController(MiniStripeDbContext db) : ControllerBase
    {

        [HttpPost]
        public async Task<IActionResult> CreateAccount(CreateAccountDto createAccount)
        {
            var account = new Account
            {
                OwnerName = createAccount.OwnerName,
                Currency = createAccount.Currency,
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            return Ok(new {account.Id, account.OwnerName, account.Currency});
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccounts(int id)
        {
            var account = await db.Accounts.FindAsync(id);

            if (account == null)
                return NotFound();
            return Ok(account);
        }
    }
}
