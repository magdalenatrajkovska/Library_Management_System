using Library.Domain.DTOs.Loan;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages.Loans
{
    public class ReturnModel : PageModel
    {
        private readonly ILoanService _loanService;

        public ReturnModel(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            await _loanService.ReturnBookAsync(new ReturnBookDto { LoanId = id });
            return RedirectToPage("Index");
        }
    }
}
