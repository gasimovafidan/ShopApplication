using ShopApp.Application.Services;
using ShopApp.Controller;
using ShopApp.Infrastructure.Data;
using ShopApp.Infrastructure.Repositories;
using ShopApp.Menus;

var context = new AppDbContext();

var categoryRepository= new CategoryRepository(context);
var productRepository= new ProductRepository(context);

var categoryService= new CategoryService(categoryRepository, productRepository);
var productService= new ProductService(productRepository, categoryRepository);

var categoryController= new CategoryController(categoryService);
var productController= new ProductController(productService);

var categoryMenu=new CategoryMenu(categoryController,productController);
var productMenu= new ProductMenu(productController,categoryController);

var mainMenu= new MainMenu(categoryMenu, productMenu, categoryController);

mainMenu.Show();
