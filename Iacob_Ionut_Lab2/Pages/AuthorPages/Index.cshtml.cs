using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Iacob_Ionut_Lab2.Data;
using Iacob_Ionut_Lab2.Models;

namespace Iacob_Ionut_Lab2.Pages.AuthorPages
{
    public class IndexModel : PageModel
    {
        private readonly Iacob_Ionut_Lab2.Data.Iacob_Ionut_Lab2Context _context;

        public IndexModel(Iacob_Ionut_Lab2.Data.Iacob_Ionut_Lab2Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
