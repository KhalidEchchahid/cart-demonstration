# E-Commerce Cart Application

A minimal e-commerce cart demonstration built with .NET 9.0 and Razor Pages, focusing on two different storage methods: **Cookies (Server-Side)** and **LocalStorage (Client-Side)**.

## Learning Objectives

This exercise demonstrates:
- **Cookies Storage**: Cart data stored in HTTP cookies, managed server-side
- **LocalStorage Storage**: Cart data stored in browser's LocalStorage using JavaScript
- Ability to toggle between both methods to compare their behavior

## Features

### Cookie-Based Cart (Server-Side)
-  Data persists across browser sessions
- Data stored on server-side
- Works across different devices (if logged in)
- HttpOnly cookies for security
- 30-day expiration

### LocalStorage-Based Cart (Client-Side)
- Data stored in browser's LocalStorage
- Pure client-side JavaScript implementation
- No server requests needed
- Device-specific storage
- Persists until manually cleared

## Project Structure

```
EcommerceCart/
├── Models/
│   ├── Product.cs          # Product model
│   └── CartItem.cs         # Cart item model
├── Services/
│   ├── ProductService.cs   # Mock product data service
│   └── CartService.cs      # Cart management service
├── Pages/
│   ├── Index.cshtml        # Home page
│   ├── Products.cshtml     # Products listing page
│   └── Cart.cshtml         # Shopping cart page
└── Program.cs              # Application configuration
```

## How to Run

1. **Navigate to the project directory:**
   ```bash
   cd EcommerceCart
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Open your browser:**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`
   - Or use the URL shown in the terminal

## How It Works

### Products Page
- Displays 6 mock products with images, descriptions, and prices
- Toggle between Cookie and LocalStorage methods
- Add products to cart using your chosen storage method

### Cart Page
- View all items in your cart
- Toggle between Cookie and LocalStorage views
- Update quantities or remove items
- See real-time total calculation
- Clear entire cart

### Storage Comparison

| Feature | Cookies | LocalStorage |
|---------|---------|--------------|
| Location | Server-side | Client-side (Browser) |
| Persistence | 30 days | Until cleared |
| Size Limit | ~4KB | ~5-10MB |
| Cross-device | Yes (if server synced) | No |
| Security | HttpOnly option | JavaScript accessible |
| Performance | Sent with every request | No network overhead |

## Technical Details

### Cookie Implementation
- Uses `IRequestCookieCollection` to read cookies
- Uses `IResponseCookies` to write cookies
- JSON serialization for cart data
- HttpOnly and IsEssential flags for security

### LocalStorage Implementation
- Pure JavaScript using `localStorage` Web API
- JSON serialization for cart data
- Event-driven updates
- No page refresh needed

## Mock Data

The application includes 6 sample products:
1. Laptop Pro 15" - $1,299.99
2. Wireless Mouse - $29.99
3. Mechanical Keyboard - $89.99
4. USB-C Hub - $45.99
5. Webcam HD - $79.99
6. Monitor 27" - $399.99

## Notes

- This is an educational exercise, not a production-ready application
- No real payment processing
- No user authentication
- No persistent database
- Bootstrap 5 for styling
- Bootstrap Icons for UI elements

## Requirements

- .NET 9.0 SDK
- Modern web browser with JavaScript enabled

## License

This is an educational project for learning purposes.
