# CoffeeBreak.Api

API minimale in .NET 10 per la pausa caffè: espone il menu delle bevande e permette di ordinarle.
Gli ordini sono conservati solo in memoria (nessun database) e si perdono al riavvio.

## Avvio

```bash
dotnet run --project src/CoffeeBreak.Api
```

L'API ascolta su `http://localhost:5080`. Le stesse richieste sono nel file [`CoffeeBreak.Api.http`](CoffeeBreak.Api.http).

## Endpoint

### `GET /menu`

Restituisce l'elenco delle bevande (espresso, cappuccino, decaffeinato).

```bash
curl http://localhost:5080/menu
```

```json
[
  { "id": "espresso", "name": "Espresso", "price": 1.20 },
  { "id": "cappuccino", "name": "Cappuccino", "price": 1.60 },
  { "id": "decaffeinato", "name": "Decaffeinato", "price": 1.40 }
]
```

### `POST /orders`

Crea un ordine. `drinkId` è obbligatorio; `quantity` è facoltativa (default 1, minimo 1).
Risponde `201 Created` con l'ordine e l'header `Location`.

```bash
curl -i -X POST http://localhost:5080/orders \
  -H "Content-Type: application/json" \
  -d '{"drinkId": "cappuccino", "quantity": 2}'
```

```json
{
  "id": "a3c9a6dd-b545-40ba-b75a-e1cd299f3cbc",
  "drinkId": "cappuccino",
  "drinkName": "Cappuccino",
  "quantity": 2,
  "total": 3.20,
  "createdAt": "2026-12-09T15:22:00.8053621+00:00"
}
```

Un `drinkId` sconosciuto (o una quantità minore di 1) risponde `400 Bad Request`:

```bash
curl -i -X POST http://localhost:5080/orders \
  -H "Content-Type: application/json" \
  -d '{"drinkId": "tè"}'
```

### `GET /orders`

Elenca gli ordini creati dall'avvio dell'applicazione.

```bash
curl http://localhost:5080/orders
```
