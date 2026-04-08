[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Add(Cart item)
    {
        _context.CartItems.Add(item);
        _context.SaveChanges();
        return Ok(item);
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_context.CartItems.ToList());
    }
}