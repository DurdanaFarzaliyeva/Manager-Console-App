using ConsoleApp15;

Manager<Product> productManager = new();

Product p1 = new Product { Id = 1, Name = "p1", Price = 2500 };
Product p2 = new Product { Id = 2, Name = "p2", Price = 1200 };
Product p3 = new Product { Id = 3, Name = "p3", Price = 50 };

productManager.Add(p1);
productManager.Add(p2);
productManager.Add(p3);
productManager.Add(p1); 

productManager.GetAll();

productManager.Remove(2);
productManager.Remove(5); 

Product updatedP1 = new Product { Id = 1, Name = "p4", Price = 3000 };
productManager.Update(updatedP1);

productManager.GetById(1);
productManager.GetAll();