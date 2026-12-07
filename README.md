# Online-Shop

{Provide a description the web app that you wrote. Describe how to start a test server on your computer and what website to open up to see the first page of the app.}

LiquorShop is an online liquor e-commerce web app built with Blazor Server and C# where customers can browse drinks, add them to a cart, and securely checkout with delivery in Cape Town. To start the test server, open the project in Visual Studio and press F5, or in terminal run `dotnet run`. Then open your browser and go to `https://localhost:5038` to see the first page, the Home / Shop page. to see if its building successfully i run dotnet build

{Describe your purpose for writing this software.}

The purpose of LiquorShop is to make it easy and safe for adults  to buy alcohol online, by allowing them to browse drinks, order from their phone, and get fast home delivery without going to a physical store, while ensuring only customers who are 18+ can order.

{Provide a link to your YouTube demonstration.  It should be a 4-5 minute demo of the software running (starting the server and navigating through the web pages) and a walkthrough of the code.}

[Software Demo Video](https://youtu.be/WRUKZIaMcs8)

# Web Pages

{Describe each of the web pages you created and how the web app transitions between each of them.  Also describe what is dynamically created on each page.}

LiquorShop has 4 main pages. The 'Home / Shop page' is the first page, it dynamically creates product cards from a list of drinks showing image, name and price. Clicking Add to Cart saves the item in CartService and the user can click Cart in the top menu to go to the 'Cart page', which dynamically lists the items in the cart, their quantities and total price. From Cart, clicking Checkout goes to the 'Checkout page', where the user enters name, email and address, and it dynamically shows validation errors and the final total. After placing a valid order, a success message and order number are dynamically created. The 'About page' is reached from the top menu and shows shop information. All pages are linked through the top navigation bar and buttons, so the user moves Shop -> Cart -> Checkout -> Order Confirmation.

# Development Environment

{Describe the tools that you used to develop the software}

The software was developed using Visual Studio as the main code editor, with C# and Blazor Server on .NET 11 for the web app logic, and HTML and CSS for the design and layout. The built-in .NET SDK and browser developer tools were used to run, test and debug the app on localhost.

{Describe the programming language that you used and any libraries.}

The app was built using C# as the main programming language, with Razor and HTML for the pages and CSS for styling. It uses the Blazor Server framework on .NET 11, and the built-in .NET libraries for validation, navigation and dependency injection, with a custom CartService class to manage the shopping cart.


# Useful Websites

{Make a list of websites that you found helpful in this project}
* [Web Site Name](https://youtu.be/gfkTfcpWqAY?si=SvfD2HWfaAl3YQ_p)
* [Web Site Name](https://youtu.be/YbRe4iIVYJk?si=c3rRM0-f3tajTJzJ)

# Future Work

{Make a list of things that you need to fix, improve, and add in the future.}
* Item 1: Add real online card payment with PayFast / SnapScan and admin panel to add, edit and remove products

* Item 2:  Add user login, registration and order history so customers can track past orders

* Item 3: Fix checkout CSS not loading on some pages and make design fully responsive on phones