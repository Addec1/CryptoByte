using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourNamespace.Data;
using YourNamespace.Models;
using System.Threading.Tasks;

namespace YourNamespace.Controllers
{
    public class OrderItemsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrderItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Usually CRUD for OrderItems handled in OrdersController

        // You can add methods here if needed
    }
}