# Warehouse Management API

## Endpoints

### Products

| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/products | Get all products (optional: ?onlyAvailable=true) |
| GET | /api/products/{id} | Get product by id |
| GET | /api/products/search | Search by name and/or supplier |
| POST | /api/products | Create a new product |
| POST | /api/products/{id}/quantity | Update product quantity |
| POST | /api/products/{id}/price | Update product price |
| POST | /api/products/{id}/image | Upload product image |
| DELETE | /api/products/{id} | Soft delete (archive) product |
| GET | /api/products/server-time | Get server time (localized) |
| POST | /api/products/{id}/assign-supplier/{supplierId} | Assign supplier to product |

### Suppliers

| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/suppliers | Get all suppliers |
| GET | /api/suppliers/{id} | Get supplier by id |
| POST | /api/suppliers | Create a new supplier |
| DELETE | /api/suppliers/{id} | Deactivate supplier |

## Homework Tasks Completed

- Task 1: Added Supplier module (model, DTO, service, controller)
- Task 2: Added Product-Supplier link endpoint
- Task 3: README created

## Swagger Screenshots

<!-- Add your screenshots below. Run the app, open Swagger UI in browser, take screenshots, save them in a folder (e.g., screenshots/), and reference them like this: -->
### Swagger UI
![swagger](screenshots/swagger.png)

### Get all products
![getallproducts](screenshots/getallproducts.png)

### Create supplier
![creatsup](screenshots/creatsup.png)

### Assign supplier to prod
![assign](screenshots/assign.png)


