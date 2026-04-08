public class CartService
{
    private readonly AppDbContext _context;

    public CartService(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Cart item)
    {
        _context.CartItems.Add(item);
        _context.SaveChanges();
    }
}